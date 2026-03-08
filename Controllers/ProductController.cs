using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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
            var products = _db.Products
                           .Include(p => p.Category)
                           .ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var categories = _db.Categories.ToList();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)

        {
            ViewBag.Categories = _db.Categories.ToList();
            ModelState.Remove("Category");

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


        public IActionResult Edit(int id)
        {
            var product = _db.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

           
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            ViewBag.Categories = _db.Categories.ToList(); 
            ModelState.Remove("Category"); 

            if (ModelState.IsValid)
            {
                _db.Products.Update(product);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

           
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = _db.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }


            _db.Products.Remove(product);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
