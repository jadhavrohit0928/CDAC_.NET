using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1_Day001.Models;

namespace WebApplication1_Day001.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult welcome()
        {
            return Content("This is a simple Controller file for the day 1 project.");
        }

        // Action that responds only to GET request
        // URL: /Demo/GetData
        [HttpGet] // Action responeds only to get requesst
        public IActionResult GetData()
        {
            var data = new { Product = 101, ProductName = "Laptop" };
            return Json(data);
        }

        //Action that redirects to the home page
        // URL: /Home/GoHome
        public IActionResult GoHome()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
