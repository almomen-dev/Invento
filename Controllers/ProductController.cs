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

        //public ProductController(InventoryDbContext db)
        //{
        //    _db = db;
        //}
        //public IActionResult Index()
        //{
        //    var products = _db.Product
        //                   .Include(p => p.Category)
        //                   .ToList();
        //    return View(products);
        //}

        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Create(Product product)

        //{
        //    if (ModelState.IsValid)
        //    {
        //        _db.Product.Add(product);
        //        _db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }
        //    else
        //    {
        //        return View(product);
        //    }

        //}

    }
}
