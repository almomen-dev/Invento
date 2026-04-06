using inventory_management_system.Data;
using inventory_management_system.Models;
using inventory_management_system.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly InventoryDbContext _db;

        public HomeController(ILogger<HomeController> logger, InventoryDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            var vm = new HomeVM
            {
                Products = _db.Products
                              .Include(p => p.SubCategory)
                              .ThenInclude(s => s.Category)
                              .OrderByDescending(p => p.Id)
                              .ToList(),  // ? REMOVED .Take(6) - now shows ALL

                Categories = _db.Categories.ToList()
            };

            return View(vm);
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
    }
}