using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
                           .Include(p => p.SubCategory)
                           .ThenInclude(s => s.Category)
                           .ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {

            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.SubCategories = _db.SubCategories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)

        {
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.SubCategories = _db.SubCategories.ToList();
           
            ModelState.Remove("SubCategory");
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
            var product = _db.Products
                        .Include(p => p.SubCategory)
                        .ThenInclude(s => s.Category)
                        .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            // Categories for first dropdown
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "CategoryName");

            // SubCategories for second dropdown
            ViewBag.SubCategories = new SelectList(_db.SubCategories, "Id", "SubCategoryName", product.SubCategoryId);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "CategoryName");
            ViewBag.SubCategories = new SelectList(_db.SubCategories, "Id", "SubCategoryName", product.SubCategoryId);


            ModelState.Remove("SubCategory"); 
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
