using inventory_management_system.Data;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class StockController : Controller
    {
        private readonly InventoryDbContext _db;

        public StockController(InventoryDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var stocks = _db.Stocks
                .Include(s => s.Product)
                    .ThenInclude(p => p.SubCategory)
                    .ThenInclude(sc => sc.Category)
                .ToList();

            return View(stocks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Products = _db.Products.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Stock stock)
        {
            ModelState.Remove("Product");

            if (ModelState.IsValid)
            {

                var existingStock = _db.Stocks.FirstOrDefault(s => s.ProductId == stock.ProductId);

                if (existingStock != null)
                {
                    // Update existing stock
                    existingStock.Quantity += stock.Quantity;
                    _db.Stocks.Update(existingStock);
                }
                else
                {
                    // Add new stock
                    _db.Stocks.Add(stock);
                }

                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = _db.Products.ToList();
            return View(stock);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var stock = _db.Stocks
                .Include(s => s.Product)
                .FirstOrDefault(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            return View(stock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Stock stock)
        {
            if (id != stock.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Stocks.Update(stock);
                    _db.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockExists(stock.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(stock);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var stock = _db.Stocks
                .Include(s => s.Product)
                .FirstOrDefault(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            return View(stock);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var stock = _db.Stocks.Find(id);

            if (stock != null)
            {
                _db.Stocks.Remove(stock);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult History(int productId)
        {
            var stockHistory = _db.Stocks
                .Include(s => s.Product)
                .Where(s => s.ProductId == productId)
                .ToList();

            if (stockHistory == null || !stockHistory.Any())
            {
                return NotFound();
            }

            ViewBag.ProductName = stockHistory.First().Product?.ProductName;
            return View(stockHistory);
        }

        private bool StockExists(int id)
        {
            return _db.Stocks.Any(e => e.Id == id);
        }
    }
}