using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace inventory_management_system.Controllers
{
    public class ProductController : Controller
    {
        private readonly InventoryDbContext _db;

        public ProductController(InventoryDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var products = _db.Products.ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Products product)

        {
            if (ModelState.IsValid)
            {
                _db.Products.Add(product);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(product);
            }

        }

    }
}
