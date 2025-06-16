using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MIDAS_Fitness.Models;
using MIDAS_Fitness.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace MIDAS_Fitness.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Landing()
        {
            // Always show landing page - supports multiple users
            return View();
        }

        public IActionResult Register()
        {
            // Anyone can register a new account
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Check if user already exists with this specific email
                    var existingUser = await _context.Users
                        .FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());

                    if (existingUser != null)
                    {
                        ModelState.AddModelError("Email", "An account with this email already exists. Please use a different email or try logging in.");
                        return View(model);
                    }

                    // Hash password securely
                    using var sha256 = SHA256.Create();
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    var passwordHash = Convert.ToBase64String(hash);

                    // Create new user - each user gets their own account
                    var user = new User
                    {
                        FirstName = model.FirstName.Trim(),
                        LastName = model.LastName.Trim(),
                        Email = model.Email.Trim().ToLower(),
                        PasswordHash = passwordHash,
                        PhoneNumber = model.PhoneNumber?.Trim(),
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Account created successfully for {user.FirstName}! Please log in with your new credentials.";
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Registration error: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred while creating your account. Please try again.");
                }
            }

            return View(model);
        }

        public IActionResult Login()
        {
            // Anyone can login with their credentials
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Hash the provided password
                    using var sha256 = SHA256.Create();
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    var passwordHash = Convert.ToBase64String(hash);

                    // Find the specific user by email and password
                    var user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower()
                                                && u.PasswordHash == passwordHash
                                                && u.IsActive);

                    if (user != null)
                    {
                        // Create user-specific claims
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                            new Claim(ClaimTypes.Email, user.Email),
                            new Claim("FirstName", user.FirstName),
                            new Claim("LastName", user.LastName),
                            new Claim("UserId", user.Id.ToString())
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe,
                            ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(1)
                        };

                        // Sign in this specific user
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity), authProperties);

                        TempData["SuccessMessage"] = $"Welcome back, {user.FirstName}! You are now logged in.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid email or password. Please check your credentials and try again.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Login error: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred during login. Please try again.");
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userName = User.FindFirst("FirstName")?.Value ?? "User";
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = $"Goodbye {userName}! You have been logged out successfully.";
            return RedirectToAction("Landing");
        }

        // Helper action to check current user status (for testing)
        public IActionResult Status()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirst("UserId")?.Value;
                var firstName = User.FindFirst("FirstName")?.Value;
                var email = User.FindFirst(ClaimTypes.Email)?.Value;

                return Json(new
                {
                    IsAuthenticated = true,
                    UserId = userId,
                    FirstName = firstName,
                    Email = email
                });
            }

            return Json(new { IsAuthenticated = false });
        }
    }
}
