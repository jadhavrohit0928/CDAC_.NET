using Microsoft.AspNetCore.Mvc;
using MyWebApplication_Day001_Task.Models;

namespace MyWebApplication_Day001_Task.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Display()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Display(Employee model)
        {
            // ModelState.Isvalid checks if the sumitted data passes all data annotation rules.
            if (ModelState.IsValid)
            {
                return View("Display", model);
            }
            // if not valid , retuns to the form with the user's data and validators errors.
            return View(model);
        }


    }
}
    