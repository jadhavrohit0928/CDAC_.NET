using Microsoft.AspNetCore.Mvc;

namespace NewDemoProject_Day002.Controllers
{

        [Route("employee")]  // Base route
        public class EmployeeController : Controller
        {
            [Route("")]  // Matches /employee
            [Route("index")]  // Matches /employee/index
            public IActionResult Index()
            {
                ViewData["Message"] = "Welcome to Employee Index Page!";
                return View();
            }

            [Route("display")]  // Matches /employee/display
            public IActionResult Display()
            {
                ViewData["Message"] = "This is the Employee Display Page.";
                return View();
            }
        }
    }
