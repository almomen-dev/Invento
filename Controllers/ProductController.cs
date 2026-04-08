using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace inventory_management_system.Controllers
{
    [Authorize]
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


        public IActionResult Details(int id)
        {
            var product = _db.Products
                           .Include(p => p.SubCategory)
                           .ThenInclude(s => s.Category)
                           .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "CategoryName");
            ViewBag.SubCategories = new SelectList(_db.SubCategories.Include(s => s.Category), "Id", "SubCategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            ModelState.Remove("SubCategory");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _db.Products.Add(product);
                _db.SaveChanges();

                // Auto-create stock for new product
                var stock = new Stock
                {
                    ProductId = product.Id,
                    Quantity = 0
                };
                _db.Stocks.Add(stock);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            
            ViewBag.SubCategories = new SelectList(_db.SubCategories.Include(s => s.Category), "Id", "SubCategoryName", product.SubCategoryId);
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _db.Products
                           .Include(p => p.SubCategory)
                           .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

          
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "CategoryName", product.SubCategory?.CategoryId);
            ViewBag.SubCategories = new SelectList(_db.SubCategories.Include(s => s.Category), "Id", "SubCategoryName", product.SubCategoryId);

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            ModelState.Remove("SubCategory");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _db.Products.Update(product);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_db.Categories, "Id", "CategoryName", product.SubCategory?.CategoryId);
            ViewBag.SubCategories = new SelectList(_db.SubCategories.Include(s => s.Category), "Id", "SubCategoryName", product.SubCategoryId);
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