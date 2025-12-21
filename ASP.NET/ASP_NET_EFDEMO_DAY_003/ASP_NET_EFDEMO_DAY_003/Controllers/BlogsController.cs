using ASP_NET_EFDEMO_DAY_003.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_EFDEMO_DAY_003.Controllers
{
    public class BlogsController : Controller
    {
        private readonly ApplicationDBContext _context;

        public BlogsController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: /Blogs
        public async Task<IActionResult> Index()
        {
            var blogs = await _context.Blogs
                .Include(b => b.Posts) // Include related posts
                .ToListAsync();

            return View(blogs);
        }
    }
}
