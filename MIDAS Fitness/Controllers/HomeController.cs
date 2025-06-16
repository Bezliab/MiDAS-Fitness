using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MIDAS_Fitness.Models;

namespace MIDAS_Fitness.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [Authorize] // Require authentication to access home page
        public IActionResult Index()
        {
            // Welcome message for authenticated users
            if (TempData["SuccessMessage"] == null)
            {
                var userName = User.FindFirst("FirstName")?.Value ?? User.Identity?.Name ?? "Member";
                ViewBag.WelcomeMessage = $"Welcome to your dashboard, {userName}!";
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
