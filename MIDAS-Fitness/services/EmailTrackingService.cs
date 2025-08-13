using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MIDAS_Fitness.Data;
using MIDAS_Fitness.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MIDAS_Fitness.Services
{
    public class EmailTrackingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl;

        public EmailTrackingService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _baseUrl = _configuration["AppSettings:BaseUrl"] ?? "https://localhost:7000";
        }

        public string GenerateTrackingId()
        {
            return $"{Guid.NewGuid():N}";
        }

        public string GenerateLinkId()
        {
            return $"{Guid.NewGuid():N}".Substring(0, 8);
        }

        public string GetTrackingPixel(string trackingId)
        {
            return $"<img src=\"{_baseUrl}/api/tracking/open/{trackingId}\" width=\"1\" height=\"1\" alt=\"\" style=\"display:none;\" />";
        }

        public async Task<string> ProcessHtmlContent(string html, string trackingId, string recipientEmail, int? userId = null)
        {
            if (string.IsNullOrEmpty(html))
                return html;

            try
            {
                // Add tracking pixel at the end of the email body
                var trackingPixel = GetTrackingPixel(trackingId);
                html = Regex.Replace(html, "</body>", $"{trackingPixel}</body>", RegexOptions.IgnoreCase);

                // If no </body> tag found, add tracking pixel at the end
                if (!html.Contains("</body>", StringComparison.OrdinalIgnoreCase))
                {
                    html += trackingPixel;
                }

                // Process all links in the HTML
                var linkPattern = new Regex("href=[\"']([^\"']+)[\"']", RegexOptions.IgnoreCase);
                var matches = linkPattern.Matches(html);

                foreach (Match match in matches)
                {
                    var originalUrl = match.Groups[1].Value;

                    // Skip tracking for anchor links, mailto links, etc.
                    if (originalUrl.StartsWith("#") ||
                        originalUrl.StartsWith("mailto:") ||
                        originalUrl.StartsWith("tel:") ||
                        originalUrl.StartsWith("javascript:") ||
                        originalUrl.Contains("/api/tracking/"))
                    {
                        continue;
                    }

                    var linkId = GenerateLinkId();
                    var trackingLink = new EmailTrackingLink
                    {
                        TrackingId = trackingId,
                        LinkId = linkId,
                        OriginalUrl = originalUrl,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.EmailTrackingLinks.Add(trackingLink);

                    // Replace the original URL with a tracking URL
                    var trackingUrl = $"{_baseUrl}/api/tracking/click/{trackingId}/{linkId}";
                    html = html.Replace(match.Value, $"href=\"{trackingUrl}\"");
                }

                await _context.SaveChangesAsync();
                return html;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing HTML content: {ex.Message}");
                return html; // Return original HTML if processing fails
            }
        }

        public async Task RecordOpenEvent(string trackingId, string emailType)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null)
                    return;

                // Check if this open event already exists to avoid duplicates
                var existingEvent = await _context.EmailTrackingEvents
                    .FirstOrDefaultAsync(e => e.TrackingId == trackingId && e.EventType == "open");

                if (existingEvent != null)
                    return; // Already recorded

                var recipientEmail = await GetRecipientEmailFromTrackingId(trackingId) ?? "unknown";

                var trackingEvent = new EmailTrackingEvent
                {
                    TrackingId = trackingId,
                    RecipientEmail = recipientEmail,
                    EmailType = emailType,
                    EventType = "open",
                    UserAgent = httpContext.Request.Headers["User-Agent"].ToString(),
                    IpAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
                    EventTime = DateTime.UtcNow
                };

                _context.EmailTrackingEvents.Add(trackingEvent);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error recording open event: {ex.Message}");
            }
        }

        public async Task RecordClickEvent(string trackingId, string linkId)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null)
                    return;

                var trackingLink = await _context.EmailTrackingLinks
                    .FirstOrDefaultAsync(t => t.TrackingId == trackingId && t.LinkId == linkId);

                if (trackingLink == null)
                    return;

                var recipientEmail = await GetRecipientEmailFromTrackingId(trackingId) ?? "unknown";
                var emailType = await GetEmailTypeFromTrackingId(trackingId) ?? "unknown";

                var trackingEvent = new EmailTrackingEvent
                {
                    TrackingId = trackingId,
                    RecipientEmail = recipientEmail,
                    EmailType = emailType,
                    EventType = "click",
                    LinkId = linkId,
                    UserAgent = httpContext.Request.Headers["User-Agent"].ToString(),
                    IpAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
                    EventTime = DateTime.UtcNow
                };

                _context.EmailTrackingEvents.Add(trackingEvent);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error recording click event: {ex.Message}");
            }
        }

        private async Task<string?> GetRecipientEmailFromTrackingId(string trackingId)
        {
            var event_ = await _context.EmailTrackingEvents
                .FirstOrDefaultAsync(e => e.TrackingId == trackingId);

            return event_?.RecipientEmail;
        }

        private async Task<string?> GetEmailTypeFromTrackingId(string trackingId)
        {
            var event_ = await _context.EmailTrackingEvents
                .FirstOrDefaultAsync(e => e.TrackingId == trackingId);

            return event_?.EmailType;
        }

        public async Task<string?> GetOriginalUrl(string trackingId, string linkId)
        {
            try
            {
                var trackingLink = await _context.EmailTrackingLinks
                    .FirstOrDefaultAsync(t => t.TrackingId == trackingId && t.LinkId == linkId);

                return trackingLink?.OriginalUrl;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting original URL: {ex.Message}");
                return null;
            }
        }

        public async Task<EmailTrackingStatistics> GetStatistics(string emailType, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                if (!startDate.HasValue)
                    startDate = DateTime.UtcNow.AddDays(-30);

                if (!endDate.HasValue)
                    endDate = DateTime.UtcNow;

                var events = await _context.EmailTrackingEvents
                    .Where(e => e.EmailType == emailType &&
                           e.EventTime >= startDate &&
                           e.EventTime <= endDate)
                    .ToListAsync();

                var uniqueEmails = events.Where(e => e.EventType == "send").Select(e => e.RecipientEmail).Distinct().Count();
                var opens = events.Count(e => e.EventType == "open");
                var clicks = events.Count(e => e.EventType == "click");

                var uniqueOpens = events
                    .Where(e => e.EventType == "open")
                    .Select(e => e.RecipientEmail)
                    .Distinct()
                    .Count();

                var uniqueClicks = events
                    .Where(e => e.EventType == "click")
                    .Select(e => e.RecipientEmail)
                    .Distinct()
                    .Count();

                return new EmailTrackingStatistics
                {
                    EmailType = emailType,
                    StartDate = startDate.Value,
                    EndDate = endDate.Value,
                    TotalEmails = uniqueEmails,
                    TotalOpens = opens,
                    UniqueOpens = uniqueOpens,
                    TotalClicks = clicks,
                    UniqueClicks = uniqueClicks,
                    OpenRate = uniqueEmails > 0 ? (double)uniqueOpens / uniqueEmails : 0,
                    ClickRate = uniqueEmails > 0 ? (double)uniqueClicks / uniqueEmails : 0,
                    ClickToOpenRate = uniqueOpens > 0 ? (double)uniqueClicks / uniqueOpens : 0
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting statistics: {ex.Message}");
                return new EmailTrackingStatistics
                {
                    EmailType = emailType,
                    StartDate = startDate ?? DateTime.UtcNow.AddDays(-30),
                    EndDate = endDate ?? DateTime.UtcNow
                };
            }
        }
    }

    public class EmailTrackingStatistics
    {
        public string EmailType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalEmails { get; set; }
        public int TotalOpens { get; set; }
        public int UniqueOpens { get; set; }
        public int TotalClicks { get; set; }
        public int UniqueClicks { get; set; }
        public double OpenRate { get; set; }
        public double ClickRate { get; set; }
        public double ClickToOpenRate { get; set; }
    }
}