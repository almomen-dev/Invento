using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class SubCategoryController : Controller
    {
        private readonly InventoryDbContext _db;
        public SubCategoryController(InventoryDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var subcategories = _db.SubCategories
                               .Include(s => s.Category)
                               .ToList();
            return View(subcategories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_db.Categories, "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(SubCategory subcategory)
        {
            ModelState.Remove("Category");
            if (ModelState.IsValid)
            {
                _db.SubCategories.Add(subcategory);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(_db.Categories, "Id", "CategoryName", subcategory.CategoryId);
            return View(subcategory);
        }

 
        public IActionResult Edit(int id)
        {
            var subcategory = _db.SubCategories
                               .Include(s => s.Category)  
                               .FirstOrDefault(s => s.Id == id);

            if (subcategory == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(_db.Categories, "Id", "CategoryName", subcategory.CategoryId);
            return View(subcategory);
        }

        [HttpPost]
        public IActionResult Edit(SubCategory subcategory)
        {
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _db.SubCategories.Update(subcategory);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(_db.Categories, "Id", "CategoryName", subcategory.CategoryId);
            return View(subcategory);
        }

        public IActionResult Delete(int id)
        {
            var subcategory = _db.SubCategories.Find(id);

            if (subcategory == null)
            {
                return NotFound();
            }

            _db.SubCategories.Remove(subcategory);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}