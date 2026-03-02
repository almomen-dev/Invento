using Microsoft.AspNetCore.Mvc;

namespace inventory_management_system.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, bool rememberMe)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string name, string username, string email, string password, string repeatPassword)
        {
            return View("Login");
        }
    }
}
