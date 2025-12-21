using Microsoft.AspNetCore.Mvc;

namespace NewDemoProject_Day002.Controllers
{
    
    [Route("student")]  // Base route for this controller
    public class StudentController : Controller
    {
        [Route("")]  // Matches /student
        [Route("index")]  // Matches /student/index
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to Student Index Page!";
            return View();
        }

        [Route("display")]  // Matches /student/display
        public IActionResult Display()
        {
            ViewData["Message"] = "This is the Student Display Page.";
            return View();
        }
    }
}
