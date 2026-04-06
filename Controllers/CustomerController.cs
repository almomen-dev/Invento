using Microsoft.AspNetCore.Mvc;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Profile()
        {
            Employee employee = Getemployee();
            return View(employee);
        }

        private Employee Getemployee() => new Employee
        {
            Id = 1,
            FullName = "Al Momen",
            Gender = "Male",
            Email = "almomen.dev@gmail.com",
           
        };
    }
}