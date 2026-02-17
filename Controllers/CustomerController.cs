using Microsoft.AspNetCore.Mvc;

namespace inventory_management_system.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }

    }
}
