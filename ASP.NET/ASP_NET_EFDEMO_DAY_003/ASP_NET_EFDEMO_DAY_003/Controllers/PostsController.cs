using ASP_NET_EFDEMO_DAY_003.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_EFDEMO_DAY_003.Controllers
{
    public class PostsController : Controller
    {
        private readonly ApplicationDBContext _context;

        public PostsController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var posts = await _context.Posts.Include(p => p.Blog).ToListAsync();
            return View(posts);
        }
    }
}
