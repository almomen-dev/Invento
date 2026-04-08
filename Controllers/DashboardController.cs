using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly InventoryDbContext _db;

        public DashboardController(InventoryDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            // Stats
            ViewBag.TotalProducts = _db.Products.Count();
            ViewBag.TotalCategories = _db.Categories.Count();
            ViewBag.TotalSubCategories = _db.SubCategories.Count();
            ViewBag.TotalStock = _db.Stocks?.Sum(s => s.Quantity) ?? 0;

            // Recent Products (last 5)
            ViewBag.RecentProducts = _db.Products
                .Include(p => p.SubCategory)
                .ThenInclude(s => s.Category)
                .OrderByDescending(p => p.Id)
                .Take(5)
                .ToList();

            // Chart Data - Products per category
            var categories = _db.Categories.ToList();
            ViewBag.CategoryNames = categories.Select(c => c.CategoryName).ToList();
            ViewBag.CategoryProductCounts = categories.Select(c =>
                _db.Products.Count(p => p.SubCategory.CategoryId == c.Id)).ToList();

            // Low Stock Products using Stock model
            var lowStockItems = _db.Stocks
                .Include(s => s.Product)
                .ThenInclude(p => p.SubCategory)
                .ThenInclude(s => s.Category)
                .Where(s => s.Quantity < 5)
                .ToList();

            ViewBag.LowStockProducts = lowStockItems;

            return View();
        }
    }
}