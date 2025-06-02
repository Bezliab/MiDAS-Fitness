using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using MIDAS_Fitness.Models;
using MIDAS_Fitness.Data;
using System.Threading.Tasks;

namespace MIDAS_Fitness.Services
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly EmailTrackingService _trackingService;
        private readonly ApplicationDbContext _context;

        public EmailService(
            IOptions<EmailSettings> emailSettings,
            EmailTrackingService trackingService,
            ApplicationDbContext context)
        {
            _emailSettings = emailSettings.Value;
            _trackingService = trackingService;
            _context = context;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, string emailType = "general", int? userId = null)
        {
            try
            {
                // Validate email settings
                if (string.IsNullOrEmpty(_emailSettings.SmtpServer) ||
                    string.IsNullOrEmpty(_emailSettings.SenderEmail) ||
                    string.IsNullOrEmpty(_emailSettings.Username) ||
                    string.IsNullOrEmpty(_emailSettings.Password))
                {
                    throw new InvalidOperationException("Email settings are not properly configured.");
                }

                // Generate tracking ID
                var trackingId = _trackingService.GenerateTrackingId();

                // Process HTML content to add tracking pixel and rewrite links
                var processedBody = await _trackingService.ProcessHtmlContent(body, trackingId, toEmail, userId);

                // Create the email message
                var mail = new MailMessage();
                mail.From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = processedBody;
                mail.IsBodyHtml = true;

                // Send the email
                using var smtp = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(mail);

                // Record initial send event
                var initialEvent = new EmailTrackingEvent
                {
                    TrackingId = trackingId,
                    RecipientEmail = toEmail,
                    EmailType = emailType,
                    EventType = "send",
                    UserId = userId,
                    EventTime = DateTime.UtcNow
                };

                _context.EmailTrackingEvents.Add(initialEvent);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the error (you can inject ILogger if needed)
                Console.WriteLine($"Email sending failed: {ex.Message}");
                throw; // Re-throw to let the calling code handle it
            }
        }

        // Overload method without tracking for simple emails
        public async Task SendSimpleEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                // Validate email settings
                if (string.IsNullOrEmpty(_emailSettings.SmtpServer) ||
                    string.IsNullOrEmpty(_emailSettings.SenderEmail) ||
                    string.IsNullOrEmpty(_emailSettings.Username) ||
                    string.IsNullOrEmpty(_emailSettings.Password))
                {
                    throw new InvalidOperationException("Email settings are not properly configured.");
                }

                // Create the email message
                var mail = new MailMessage();
                mail.From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                // Send the email
                using var smtp = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(mail);
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Simple email sending failed: {ex.Message}");
                throw;
            }
        }
    }
}