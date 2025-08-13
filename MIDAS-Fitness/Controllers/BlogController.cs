using Microsoft.AspNetCore.Mvc;
using MIDAS_Fitness.Models;
using MIDAS_Fitness.Data;
using Microsoft.EntityFrameworkCore;

namespace MIDAS_Fitness.Controllers
{
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlogController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 9)
        {
            var totalPosts = await _context.BlogPosts.Where(p => p.IsPublished).CountAsync();
            var posts = await _context.BlogPosts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.CreatedDate) // Newest posts first
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalPosts / pageSize);
            ViewBag.HasMorePosts = page * pageSize < totalPosts;

            return View(posts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null || !post.IsPublished)
            {
                return NotFound();
            }

            // Increment view count
            post.ViewCount++;
            await _context.SaveChangesAsync();

            return View(post);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPost model, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "blog");
                        if (!Directory.Exists(uploadsPath))
                            Directory.CreateDirectory(uploadsPath);

                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                        var filePath = Path.Combine(uploadsPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        model.ImagePath = $"/images/blog/{fileName}";
                    }

                    model.CreatedDate = DateTime.Now;
                    _context.BlogPosts.Add(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Blog post created successfully! Your post is now live.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating the blog post.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> LoadMore(int page = 2, int pageSize = 6)
        {
            var posts = await _context.BlogPosts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var totalPosts = await _context.BlogPosts.Where(p => p.IsPublished).CountAsync();
            var hasMorePosts = page * pageSize < totalPosts;

            return Json(new
            {
                posts = posts.Select(p => new {
                    id = p.Id,
                    title = p.Title,
                    subtitle = p.Subtitle,
                    imagePath = p.ImagePath ?? "/images/placeholder-blog.jpg",
                    author = p.Author,
                    createdDate = p.CreatedDate.ToString("MMM dd, yyyy")
                }),
                hasMorePosts = hasMorePosts,
                nextPage = page + 1
            });
        }
    }
}
