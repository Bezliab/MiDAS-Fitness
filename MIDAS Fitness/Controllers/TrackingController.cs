using Microsoft.AspNetCore.Mvc;
using MIDAS_Fitness.Services;
using System.Threading.Tasks;

namespace MIDAS_Fitness.Controllers
{
    [Route("api/tracking")]
    [ApiController]
    public class TrackingController : ControllerBase
    {
        private readonly EmailTrackingService _trackingService;

        public TrackingController(EmailTrackingService trackingService)
        {
            _trackingService = trackingService;
        }

        [HttpGet("open/{trackingId}")]
        public async Task<IActionResult> TrackOpen(string trackingId)
        {
            // Record the open event
            await _trackingService.RecordOpenEvent(trackingId, "unknown");

            // Return a 1x1 transparent GIF
            byte[] transparentGif = {
                0x47, 0x49, 0x46, 0x38, 0x39, 0x61, 0x01, 0x00, 0x01, 0x00, 0x80, 0x00,
                0x00, 0xFF, 0xFF, 0xFF, 0x00, 0x00, 0x00, 0x21, 0xF9, 0x04, 0x01, 0x00,
                0x00, 0x00, 0x00, 0x2C, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00, 0x01, 0x00,
                0x00, 0x02, 0x02, 0x44, 0x01, 0x00, 0x3B
            };

            return File(transparentGif, "image/gif");
        }

        [HttpGet("click/{trackingId}/{linkId}")]
        public async Task<IActionResult> TrackClick(string trackingId, string linkId)
        {
            // Record the click event
            await _trackingService.RecordClickEvent(trackingId, linkId);

            // Get the original URL and redirect
            var originalUrl = await _trackingService.GetOriginalUrl(trackingId, linkId);

            if (string.IsNullOrEmpty(originalUrl))
                return NotFound();

            return Redirect(originalUrl);
        }
    }
}