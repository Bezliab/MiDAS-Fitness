using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MIDAS_Fitness.Models;
using System.Web;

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
                    // Create message content
                    var messageContent = $"Hi MiDAS Fitness! 👋\n\n" +
                                       $"Name: {model.Name}\n" +
                                       $"Email: {model.Email}\n" +
                                       $"Phone: {model.Phone}\n" +
                                       $"Location: {model.Location}\n" +
                                       $"Preferred Gym: {model.PreferredGym}\n" +
                                       $"Fitness Goal: {model.FitnessGoal}\n\n" +
                                       $"Message: {model.Message}\n\n" +
                                       $"Please contact me via: {model.ContactMethod}";

                    // URL encode the message
                    var encodedMessage = HttpUtility.UrlEncode(messageContent);

                    // Generate URLs for different contact methods
                    var whatsappUrl = $"https://wa.me/2341234567890?text={encodedMessage}";
                    var twitterUrl = $"https://twitter.com/intent/tweet?text={HttpUtility.UrlEncode($"@MidasFitness {model.Message}")}";

                    // Store the URLs in ViewBag for JavaScript to use
                    ViewBag.WhatsAppUrl = whatsappUrl;
                    ViewBag.TwitterUrl = twitterUrl;
                    ViewBag.ContactMethod = model.ContactMethod;
                    ViewBag.ShowRedirect = true;

                    TempData["SuccessMessage"] = $"Thank you {model.Name}! Your message is ready to send via {model.ContactMethod}.";

                    return View(model);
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
