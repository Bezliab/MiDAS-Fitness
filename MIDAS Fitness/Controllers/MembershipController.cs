using Microsoft.AspNetCore.Mvc;
using MIDAS_Fitness.Models;
using MIDAS_Fitness.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MIDAS_Fitness.Services;

namespace MIDAS_Fitness.Controllers
{
    public class MembershipController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public MembershipController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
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
                // Make sure Id is not set (let the database generate it)
                model.Id = 0;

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
                    try
                    {
                        // Extract the base64 data - handle both formats with and without data:image prefix
                        var base64Data = photoData;
                        if (photoData.Contains(","))
                        {
                            base64Data = photoData.Substring(photoData.IndexOf(",") + 1);
                        }

                        var bytes = Convert.FromBase64String(base64Data);
                        var fileName = $"{Guid.NewGuid()}.png";
                        var filePath = Path.Combine(assetsPath, fileName);
                        await System.IO.File.WriteAllBytesAsync(filePath, bytes);
                        model.ProfilePhotoPath = $"/uploads/{fileName}";
                    }
                    catch (FormatException)
                    {
                        // If there's an issue with the base64 format, log it but continue
                        Console.WriteLine("Invalid base64 string format in photoData");
                        // Don't set ProfilePhotoPath if we can't process the image
                    }
                }

                // Check if email already exists
                var existingUser = await _context.PersonalDetails
                    .FirstOrDefaultAsync(p => p.Email == model.Email);

                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    var offer = GetOffers().FirstOrDefault(o => o.Id == id);
                    ViewBag.OfferId = id;
                    ViewData["Offer"] = offer;
                    return View(model);
                }

                // Ensure all required fields are set
                if (string.IsNullOrEmpty(model.FirstName) ||
                    string.IsNullOrEmpty(model.LastName) ||
                    string.IsNullOrEmpty(model.Email) ||
                    string.IsNullOrEmpty(model.PasswordHash))
                {
                    ModelState.AddModelError("", "Please fill in all required fields.");
                    var offer = GetOffers().FirstOrDefault(o => o.Id == id);
                    ViewBag.OfferId = id;
                    ViewData["Offer"] = offer;
                    return View(model);
                }

                // Save to database - use a transaction for safety
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        _context.PersonalDetails.Add(model);
                        await _context.SaveChangesAsync();

                        // If we get here, commit the transaction
                        await transaction.CommitAsync();

                        // Get the generated ID
                        int userId = model.Id;

                        return RedirectToAction("Terms", new { id = id, userId = userId });
                    }
                    catch (Exception ex)
                    {
                        // Roll back the transaction
                        await transaction.RollbackAsync();

                        // Log the specific error details
                        Console.WriteLine($"Database Error: {ex.Message}");
                        Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                        Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                        throw; // Re-throw to be caught by the outer catch block
                    }
                }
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

                // Add more specific error message based on the exception type
                if (ex is DbUpdateException)
                {
                    ModelState.AddModelError("", "A database error occurred. This could be due to duplicate information or missing required fields.");
                }
                else
                {
                    ModelState.AddModelError("", "An error occurred while saving your details. Please try again.");
                }

                return View(model);
            }
        }

        public async Task<IActionResult> Terms(int id, int userId)
        {
            // Get the specific offer
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            // Get the user details
            var user = await _context.PersonalDetails.FindAsync(userId);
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
        public async Task<IActionResult> AcceptTerms(int id, int userId, bool acceptTerms)
        {
            if (!acceptTerms)
            {
                TempData["ErrorMessage"] = "You must accept the terms and conditions to continue.";
                return RedirectToAction("Terms", new { id, userId });
            }

            try
            {
                // Get the user details
                var user = await _context.PersonalDetails.FindAsync(userId);
                if (user == null) return NotFound();

                // Get the offer details
                var offer = GetOffers().FirstOrDefault(o => o.Id == id);
                if (offer == null) return NotFound();
                Console.WriteLine(userId);

                // Send confirmation email with tracking
                string subject = "MiDAS Fitness - Terms & Conditions Accepted";
                string body = GenerateTermsAcceptanceEmail(user, offer);

                // Use the emailType parameter to categorize this email for tracking
                await _emailService.SendEmailAsync(user.Email, subject, body, "terms_acceptance", userId);

                // Redirect to payment with both id and userId
                return RedirectToAction("Payment", new { id, userId });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Email Error: {ex.Message}");

                // Add a warning message but still continue to payment
                TempData["WarningMessage"] = "We couldn't send you a confirmation email, but your registration is proceeding.";

                // Redirect to payment even if email fails
                return RedirectToAction("Payment", new { id, userId });
            }
        }

        private string GenerateTermsAcceptanceEmail(PersonalDetails user, MembershipOffer offer)
        {
            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        line-height: 1.6;
                        color: #333;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        padding: 20px;
                    }}
                    .header {{
                        background-color: #000;
                        color: #fff;
                        padding: 20px;
                        text-align: center;
                    }}
                    .content {{
                        padding: 20px;
                        background-color: #f9f9f9;
                    }}
                    .footer {{
                        text-align: center;
                        margin-top: 20px;
                        font-size: 12px;
                        color: #777;
                    }}
                    .button {{
                        display: inline-block;
                        background-color: #000;
                        color: #fff;
                        padding: 10px 20px;
                        text-decoration: none;
                        border-radius: 4px;
                        margin-top: 20px;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>MiDAS Fitness</h1>
                    </div>
                    <div class='content'>
                        <h2>Terms & Conditions Accepted</h2>
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Thank you for accepting our Terms & Conditions. Your membership registration is almost complete!</p>
                        
                        <h3>Membership Details:</h3>
                        <ul>
                            <li><strong>Membership Type:</strong> {offer.Title}</li>
                            <li><strong>Duration:</strong> {offer.Duration}</li>
                            <li><strong>Full Cost:</strong> ₦{offer.FullCost:N2}</li>
                            <li><strong>Signup Fee:</strong> ₦{offer.SignupFee:N2}</li>
                            <li><strong>Location:</strong> {offer.Location}</li>
                        </ul>
                        
                        <p>Please proceed to complete your payment to activate your membership.</p>
                        
                        <p>If you have any questions, please don't hesitate to contact us.</p>
                        
                        <p>Best regards,<br>MiDAS Fitness Team</p>
                    </div>
                    <div class='footer'>
                        <p>© {DateTime.Now.Year} MiDAS Fitness. All rights reserved.</p>
                    </div>
                </div>
            </body>
            </html>";
        }

        public async Task<IActionResult> Payment(int id, int userId)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            var user = await _context.PersonalDetails.FindAsync(userId);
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

            var user = await _context.PersonalDetails.FindAsync(userId);
            if (user == null) return NotFound();

            // In a real application, you would process the payment here
            // For now, we'll just redirect to the confirmation page

            return RedirectToAction("Confirmation", new { id, userId });
        }

        public async Task<IActionResult> Confirmation(int id, int userId)
        {
            var offer = GetOffers().FirstOrDefault(o => o.Id == id);
            if (offer == null) return NotFound();

            var user = await _context.PersonalDetails.FindAsync(userId);
            if (user == null) return NotFound();

            ViewBag.OfferId = id;
            ViewBag.UserId = userId;
            ViewData["Offer"] = offer;
            ViewData["User"] = user;

            return View();
        }
    }
}