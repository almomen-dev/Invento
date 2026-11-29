using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages Product Category CRUD operations via ICategoryService.
/// </summary>
[Authorize]
public class ProductCategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public ProductCategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(categories);
    }

    public async Task<IActionResult> Details(int id)
    {
        var details = await _categoryService.GetCategoryDetailsAsync(id);
        if (details == null)
        {
            return NotFound();
        }

        return View(details);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormDto form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var created = await _categoryService.CreateCategoryAsync(form);
        TempData["Success"] = $"Category '{created.CategoryName}' created successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _categoryService.GetCategoryForEditAsync(id);
        if (form == null)
        {
            return NotFound();
        }

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormDto form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var updated = await _categoryService.UpdateCategoryAsync(form);
        if (updated == null)
        {
            return NotFound();
        }

        TempData["Success"] = $"Category '{updated.CategoryName}' updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.DeleteCategoryAsync(id);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? "Category deleted successfully!"
            : "Category not found.";

        return RedirectToAction(nameof(Index));
    }
}
