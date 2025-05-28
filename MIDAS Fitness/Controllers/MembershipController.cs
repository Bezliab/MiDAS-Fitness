
using Microsoft.AspNetCore.Mvc;
using MIDAS_Fitness.Models;
using MIDAS_Fitness.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace MIDAS_Fitness.Controllers
{
    public class MembershipController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MembershipController(ApplicationDbContext context)
        {
            _context = context;
        }

        private static List<MembershipOffer> GetOffers() => new List<MembershipOffer>
            {
                new MembershipOffer { Id = 1, Title = "1 Year Akala", Duration = "12 months access", SignupFee = 10750, Tax = 0, FullCost = 209700, Location = "Akala" },
                new MembershipOffer { Id = 2, Title = "6 Months Akala", Duration = "6 months access", SignupFee = 6000, Tax = 0, FullCost = 120000, Location = "Akala" },
                new MembershipOffer { Id = 3, Title = "3 Months Akala", Duration = "3 months access", SignupFee = 3500, Tax = 0, FullCost = 65000, Location = "Akala" },
                new MembershipOffer { Id = 4, Title = "1 Year Bodija", Duration = "12 months access", SignupFee = 11000, Tax = 0, FullCost = 215000, Location = "Bodija" },
                new MembershipOffer { Id = 5, Title = "6 Months Bodija", Duration = "6 months access", SignupFee = 6500, Tax = 0, FullCost = 125000, Location = "Bodija" },
                new MembershipOffer { Id = 6, Title = "3 Months Bodija", Duration = "3 months access", SignupFee = 4000, Tax = 0, FullCost = 70000, Location = "Bodija" },
                new MembershipOffer { Id = 7, Title = "1 Month All Access", Duration = "1 month access", SignupFee = 2000, Tax = 0, FullCost = 25000, Location = "All Branches" }
            };

        public IActionResult Index()
        {
            var offers = GetOffers();
            return View(offers);
        }

        public IActionResult Details(int id)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            ViewBag.OfferId = id;
            ViewData["Offer"] = offer;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Details(int id, PersonalDetails model, IFormFile? profilePhoto, string? photoData)
        {
            // Remove profilePhoto validation from ModelState if we have photoData
            if (!string.IsNullOrEmpty(photoData))
            {
                ModelState.Remove("profilePhoto");
            }

            if (!ModelState.IsValid)
            {
                // Get the offer to pass back to the view
                var offer = GetOffers().FirstOrDefault(o => o.Id == id);
                ViewBag.OfferId = id;
                ViewData["Offer"] = offer;
                return View(model);
            }

            try
            {
                // Hash the password
                using var sha256 = SHA256.Create();
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.PasswordHash));
                model.PasswordHash = Convert.ToBase64String(hash);

                // Handle image upload
                string assetsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(assetsPath))
                    Directory.CreateDirectory(assetsPath);

                if (profilePhoto != null && profilePhoto.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profilePhoto.FileName)}";
                    var filePath = Path.Combine(assetsPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePhoto.CopyToAsync(stream);
                    }
                    model.ProfilePhotoPath = $"/uploads/{fileName}";
                }
                else if (!string.IsNullOrEmpty(photoData))
                {
                    var base64Data = photoData.Substring(photoData.IndexOf(",") + 1);
                    var bytes = Convert.FromBase64String(base64Data);
                    var fileName = $"{Guid.NewGuid()}.png";
                    var filePath = Path.Combine(assetsPath, fileName);
                    await System.IO.File.WriteAllBytesAsync(filePath, bytes);
                    model.ProfilePhotoPath = $"/uploads/{fileName}";
                }

                // Save to database
                _context.PersonalDetails.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Terms", new { id = id, userId = model.Id });
            }
            catch (Exception ex)
            {
                // Log the specific error
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Get the offer to pass back to the view
                var offer = GetOffers().FirstOrDefault(o => o.Id == id);
                ViewBag.OfferId = id;
                ViewData["Offer"] = offer;
                
                ModelState.AddModelError("", "An error occurred while saving your details. Please try again.");
                return View(model);
            }
        }




        public IActionResult Terms(int id, int userId)
        {
            // Get the specific offer
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();
            
            // Get the user details
            var user = _context.PersonalDetails.Find(userId);
            if (user == null) return NotFound();
            
            // Pass data to the view
            ViewBag.OfferId = id;
            ViewBag.UserId = userId;
            ViewData["Offer"] = offer;
            ViewData["User"] = user;
            
            // Load all membership offers to display in the view
            var offers = GetOffers();
            ViewData["Offers"] = offers;

            return View();
        }

        [HttpPost]
        public IActionResult AcceptTerms(int id, int userId, bool acceptTerms)
        {
            if (!acceptTerms)
            {
                TempData["ErrorMessage"] = "You must accept the terms and conditions to continue.";
                return RedirectToAction("Terms", new { id, userId });
            }

            // Redirect to payment with both id and userId
            return RedirectToAction("Payment", new { id, userId });
        }
        
        public IActionResult Payment(int id, int userId)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            var user = _context.PersonalDetails.Find(userId);
            if (user == null) return NotFound();

            ViewBag.OfferId = id;
            ViewBag.UserId = userId;
            ViewData["Offer"] = offer;
            ViewData["User"] = user;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment(int id, int userId)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            var user = _context.PersonalDetails.Find(userId);
            if (user == null) return NotFound();

            // In a real application, you would process the payment here
            // For now, we'll just redirect to the confirmation page

            return RedirectToAction("Confirmation", new { id, userId });
        }

        public IActionResult Confirmation(int id, int userId)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            var user = _context.PersonalDetails.Find(userId);
            if (user == null) return NotFound();

            ViewBag.OfferId = id;
            ViewBag.UserId = userId;
            ViewData["Offer"] = offer;
            ViewData["User"] = user;

            return View();
        }
    }
}
