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
            // Check if cookie exists to determine if welcome message should be shown
            bool welcomeShown = Request.Cookies.ContainsKey("welcomeShown") && Request.Cookies["welcomeShown"] == "true";

            // Only show welcome message if it hasn't been shown before
            if (!welcomeShown && TempData["SuccessMessage"] == null)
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
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Log the contact form submission
                    _logger.LogInformation($"Contact form submitted by {model.Name} ({model.Email})");

                    // Set success message
                    TempData["SuccessMessage"] = $"Thank you {model.Name}! Your message has been sent successfully. We will contact you soon at {model.Email}.";

                    // Set a session flag to prevent multiple submissions
                    HttpContext.Session.SetString("ContactFormSubmitted", "true");

                    // Redirect to prevent form resubmission
                    return RedirectToAction("Contact");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing contact form");
                    ModelState.AddModelError("", "An error occurred while processing your message. Please try again.");
                }
            }

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
