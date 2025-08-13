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
            Console.WriteLine($"AcceptTerms called with id: {id}, userId: {userId}, acceptTerms: {acceptTerms}");

            if (!acceptTerms)
            {
                TempData["ErrorMessage"] = "You must accept the terms and conditions to continue.";
                return RedirectToAction("Terms", new { id, userId });
            }

            try
            {
                // Get the user details with fallback
                PersonalDetails? user = null;
                MembershipOffer? offer = null;
                string userEmail = "user@example.com"; // Default fallback
                string userName = "Valued Customer"; // Default fallback

                try
                {
                    user = await _context.PersonalDetails.FindAsync(userId);
                    offer = GetOffers().FirstOrDefault(o => o.Id == id);

                    if (user != null)
                    {
                        userEmail = user.Email;
                        userName = $"{user.FirstName} {user.LastName}";
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving user/offer data: {ex.Message}");
                    // Continue with default values
                }

                // Send confirmation email with simplified approach
                string subject = "MiDAS Fitness - Terms & Conditions Accepted";
                string body = GenerateSimpleTermsAcceptanceEmail(userName, offer);

                try
                {
                    // Use the simple email method without tracking
                    await _emailService.SendSimpleEmailAsync(userEmail, subject, body);
                    TempData["SuccessMessage"] = "Terms accepted successfully! A confirmation email has been sent.";
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"Email Error: {emailEx.Message}");
                    TempData["WarningMessage"] = "Terms accepted! However, we couldn't send you a confirmation email. Your registration is still proceeding.";
                }

                // Check if user wants to organize payment in facility
                if (user != null && user.OrganizePaymentInFacility)
                {
                    // Skip payment and go directly to confirmation
                    TempData["PaymentMessage"] = "You have chosen to organize payment at the facility. Please visit our location to complete your payment.";
                    return RedirectToAction("Confirmation", new { id, userId });
                }
                else
                {
                    // Proceed to payment page
                    return RedirectToAction("Payment", new { id, userId });
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't stop the process
                Console.WriteLine($"General Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                TempData["ErrorMessage"] = "An error occurred while processing your request. Please try again.";
                return RedirectToAction("Terms", new { id, userId });
            }
        }

        private string GenerateSimpleTermsAcceptanceEmail(string userName, MembershipOffer? offer)
        {
            var offerTitle = offer?.Title ?? "Membership Plan";
            var offerDuration = offer?.Duration ?? "Access to gym facilities";
            var offerCost = offer?.FullCost.ToString("N2") ?? "0.00";
            var offerSignupFee = offer?.SignupFee.ToString("N2") ?? "0.00";
            var offerLocation = offer?.Location ?? "All Locations";

            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        line-height: 1.6;
                        color: #333;
                        max-width: 600px;
                        margin: 0 auto;
                        padding: 20px;
                    }}
                    .header {{
                        background-color: #000;
                        color: #fff;
                        padding: 20px;
                        text-align: center;
                        border-radius: 8px 8px 0 0;
                    }}
                    .content {{
                        padding: 30px;
                        background-color: #f9f9f9;
                        border-radius: 0 0 8px 8px;
                    }}
                    .footer {{
                        text-align: center;
                        margin-top: 20px;
                        font-size: 12px;
                        color: #777;
                    }}
                    .highlight {{
                        background-color: #fff;
                        padding: 15px;
                        border-radius: 5px;
                        margin: 15px 0;
                    }}
                </style>
            </head>
            <body>
                <div class='header'>
                    <h1>MiDAS Fitness</h1>
                    <p>Your Fitness Journey Starts Here</p>
                </div>
                <div class='content'>
                    <h2>Terms & Conditions Accepted ✓</h2>
                    <p>Dear {userName},</p>
                    <p>Thank you for accepting our Terms & Conditions! Your membership registration is progressing smoothly.</p>
                    
                    <div class='highlight'>
                        <h3>Your Membership Details:</h3>
                        <p><strong>Plan:</strong> {offerTitle}</p>
                        <p><strong>Duration:</strong> {offerDuration}</p>
                        <p><strong>Total Cost:</strong> ₦{offerCost}</p>
                        <p><strong>Signup Fee:</strong> ₦{offerSignupFee}</p>
                        <p><strong>Location:</strong> {offerLocation}</p>
                    </div>
                    
                    <p><strong>Next Step:</strong> Please complete your payment to activate your membership.</p>
                    
                    <p>If you have any questions or need assistance, please don't hesitate to contact our support team.</p>
                    
                    <p>Welcome to the MiDAS Fitness family!</p>
                    
                    <p>Best regards,<br>
                    <strong>MiDAS Fitness Team</strong></p>
                </div>
                <div class='footer'>
                    <p>© {DateTime.Now.Year} MiDAS Fitness. All rights reserved.</p>
                    <p>This is an automated message. Please do not reply to this email.</p>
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

        [HttpGet]
        public async Task<IActionResult> TestEmail(string email = "test@example.com")
        {
            try
            {
                string subject = "MiDAS Fitness - Test Email";
                string body = @"
                    <h1>Test Email</h1>
                    <p>This is a test email to verify your email configuration is working.</p>
                    <p>If you receive this email, your email settings are configured correctly.</p>
                ";

                await _emailService.SendSimpleEmailAsync(email, subject, body);

                return Json(new { success = true, message = $"Test email sent successfully to {email}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Email failed: {ex.Message}" });
            }
        }
    }
}