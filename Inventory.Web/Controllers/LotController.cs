using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages Product Lots, pricing details, and approval decisions via ILotService.
/// </summary>
[Authorize]
public class LotController : Controller
{
    private readonly ILotService _lotService;
    private readonly IAppLogger _logger;

    public LotController(ILotService lotService, IAppLogger logger)
    {
        _lotService = lotService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var lots = await _lotService.GetAllLotsAsync();
            return View(lots);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error loading lots.", ex);
            TempData["Error"] = "Unable to load lots.";
            return View(new List<LotDto>());
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var details = await _lotService.GetLotDetailsPageAsync(id);
        if (details == null)
        {
            return NotFound();
        }

        return View(details);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateProductsAsync();
        return View(new LotFormDto { EntryDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LotFormDto form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var created = await _lotService.CreateLotAsync(form);
                TempData["Success"] = $"Lot #{created.LotNumber} created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error creating lot.", ex);
                TempData["Error"] = "Failed to create lot.";
            }
        }

        await PopulateProductsAsync(form.ProductId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _lotService.GetLotForEditAsync(id);
        if (form == null)
        {
            return NotFound();
        }

        await PopulateProductsAsync(form.ProductId);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LotFormDto form)
    {
        if (id != form.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var updated = await _lotService.UpdateLotAsync(form);
                if (updated != null)
                {
                    TempData["Success"] = $"Lot #{updated.LotNumber} updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Lot not found.";
            }
            catch (Exception ex)
            {
                _logger.LogError("Error updating lot.", ex);
                TempData["Error"] = "Failed to update lot.";
            }
        }

        await PopulateProductsAsync(form.ProductId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var lot = await _lotService.GetLotByIdAsync(id);
        if (lot == null)
        {
            return NotFound();
        }

        return View(lot);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var deleted = await _lotService.DeleteLotAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Lot deleted successfully!"
                : "Lot not found.";
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting lot.", ex);
            TempData["Error"] = "Failed to delete lot.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var approved = await _lotService.ApproveLotAsync(id, approverId: 1);
        TempData[approved ? "Success" : "Error"] = approved
            ? "Lot approved and marked Active."
            : "Could not approve lot.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var rejected = await _lotService.RejectLotAsync(id, approverId: 1);
        TempData[rejected ? "Success" : "Error"] = rejected
            ? "Lot rejected and stock adjusted."
            : "Could not reject lot.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateProductsAsync(int? selectedProductId = null)
    {
        var products = await _lotService.GetProductsDropdownAsync();
        ViewBag.Products = new SelectList(products, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Name), selectedProductId);
    }
}
