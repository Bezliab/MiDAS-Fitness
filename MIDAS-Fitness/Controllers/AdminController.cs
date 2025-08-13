using Microsoft.AspNetCore.Mvc;
using MIDAS_Fitness.Services;
using System;
using System.Threading.Tasks;

namespace MIDAS_Fitness.Controllers
{
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly EmailTrackingService _trackingService;

        public AdminController(EmailTrackingService trackingService)
        {
            _trackingService = trackingService;
        }

        [HttpGet("email-analytics")]
        public async Task<IActionResult> EmailAnalytics(string emailType = "terms_acceptance", int days = 30)
        {
            var startDate = DateTime.UtcNow.AddDays(-days);
            var endDate = DateTime.UtcNow;

            var statistics = await _trackingService.GetStatistics(emailType, startDate, endDate);

            ViewBag.EmailType = emailType;
            ViewBag.Days = days;

            return View(statistics);
        }
    }
}