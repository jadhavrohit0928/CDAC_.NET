using Microsoft.AspNetCore.Mvc;
using WebApplication1_Day001.Models;

namespace WebApplication1_Day001.Controllers
{
    public class StudentsController : Controller
    {
        
        public IActionResult Index()
        {
            // 1. create a Model and populates its data
            var ViewModel = new GreetingViewModel
            {
                Message = "HEllo This is the project you dont Know!!!!!!!"
            };
            return View(ViewModel);
        }
    }
}
