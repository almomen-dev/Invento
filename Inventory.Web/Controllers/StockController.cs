using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages Product Stock levels and history via IStockService.
/// </summary>
[Authorize]
public class StockController : Controller
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    public async Task<IActionResult> Index()
    {
        var stocks = await _stockService.GetAllStocksAsync();
        return View(stocks);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? productId = null)
    {
        await PopulateProductsAsync(productId);
        return View(new StockFormDto { ProductId = productId ?? 0, Quantity = 1 });
    }

    // Convenience route used by Dashboard Low Stock "Add Stock" button
    [HttpGet]
    public IActionResult AddStock(int id)
    {
        return RedirectToAction(nameof(Create), new { productId = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StockFormDto form)
    {
        if (ModelState.IsValid)
        {
            await _stockService.AddOrIncrementStockAsync(form);
            TempData["Success"] = "Stock added successfully!";
            return RedirectToAction(nameof(Index));
        }

        await PopulateProductsAsync(form.ProductId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _stockService.GetStockForEditAsync(id);
        if (form == null)
        {
            return NotFound();
        }

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StockFormDto form)
    {
        if (id != form.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var updated = await _stockService.UpdateStockAsync(form);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["Success"] = "Stock updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var stock = await _stockService.GetStockByIdAsync(id);
        if (stock == null)
        {
            return NotFound();
        }

        return View(stock);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _stockService.DeleteStockAsync(id);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? "Stock record deleted!"
            : "Stock record not found.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> History(int productId)
    {
        var stockHistory = await _stockService.GetStockHistoryAsync(productId);
        if (stockHistory.Count == 0)
        {
            return NotFound();
        }

        ViewBag.ProductName = stockHistory.First().ProductName;
        return View(stockHistory);
    }

    private async Task PopulateProductsAsync(int? selectedProductId = null)
    {
        var products = await _stockService.GetProductsDropdownAsync();
        ViewBag.Products = new SelectList(products, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Name), selectedProductId);
    }
}
