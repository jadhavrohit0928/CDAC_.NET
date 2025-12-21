using Microsoft.AspNetCore.Mvc;
using Product_Application_Day001.Models;

namespace Product_Application_Day001.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDetailsModel model)
        {
            // ModelState.Isvalid checks if the sumitted data passes all data annotation rules.
            if(ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            // if not valid , retuns to the form with the user's data and validators errors.
            return View(model);
        }
        
        
    }
}
*/