using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages SubCategory CRUD operations via ISubCategoryService.
/// </summary>
[Authorize]
public class SubCategoryController : Controller
{
    private readonly ISubCategoryService _subCategoryService;

    public SubCategoryController(ISubCategoryService subCategoryService)
    {
        _subCategoryService = subCategoryService;
    }

    public async Task<IActionResult> Index()
    {
        var subCategories = await _subCategoryService.GetAllSubCategoriesAsync();
        return View(subCategories);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new SubCategoryFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubCategoryFormDto form)
    {
        if (ModelState.IsValid)
        {
            var created = await _subCategoryService.CreateSubCategoryAsync(form);
            TempData["Success"] = $"SubCategory '{created.SubCategoryName}' created successfully!";
            return RedirectToAction(nameof(Index));
        }

        await PopulateCategoriesAsync(form.CategoryId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _subCategoryService.GetSubCategoryForEditAsync(id);
        if (form == null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(form.CategoryId);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SubCategoryFormDto form)
    {
        if (ModelState.IsValid)
        {
            var updated = await _subCategoryService.UpdateSubCategoryAsync(form);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["Success"] = $"SubCategory '{updated.SubCategoryName}' updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        await PopulateCategoriesAsync(form.CategoryId);
        return View(form);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _subCategoryService.DeleteSubCategoryAsync(id);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? "SubCategory deleted successfully!"
            : "SubCategory not found.";

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selectedId = null)
    {
        var categories = await _subCategoryService.GetCategoriesDropdownAsync();
        ViewBag.CategoryId = new SelectList(categories, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Name), selectedId);
    }
}
