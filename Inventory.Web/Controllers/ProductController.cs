using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages Product CRUD screens. Uses IProductService and ProductDto/ProductFormDto only.
/// </summary>
[Authorize]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly IAppLogger _logger;

    public ProductController(IProductService productService, IAppLogger logger)
    {
        _productService = productService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            _logger.LogInfo($"Loaded {products.Count} products successfully.");
            return View(products);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error loading products.", ex);
            TempData["Error"] = "Unable to load products.";
            return View(new List<ProductDto>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new ProductFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormDto form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var created = await _productService.CreateProductAsync(form);
                TempData["Success"] = $"Product '{created.ProductName}' created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error creating product.", ex);
                TempData["Error"] = "Failed to create product.";
            }
        }

        await PopulateDropdownsAsync(form.CategoryId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _productService.GetProductForEditAsync(id);
        if (form == null)
        {
            return NotFound();
        }

        await PopulateDropdownsAsync(form.CategoryId);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormDto form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var updated = await _productService.UpdateProductAsync(form);
                if (updated != null)
                {
                    TempData["Success"] = $"Product '{updated.ProductName}' updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Product not found.";
            }
            catch (Exception ex)
            {
                _logger.LogError("Error updating product.", ex);
                TempData["Error"] = "Failed to update product.";
            }
        }

        await PopulateDropdownsAsync(form.CategoryId);
        return View(form);
    }

    // Supports cascading Category -> SubCategory dropdowns in Create and Edit views
    [HttpGet]
    public async Task<IActionResult> GetSubCategories(int? categoryId)
    {
        var items = categoryId.HasValue && categoryId.Value > 0
            ? await _productService.GetSubCategoriesDropdownAsync(categoryId.Value)
            : await _productService.GetSubCategoriesDropdownAsync();

        return Json(items.Select(x => new { id = x.Id, name = x.Name }));
    }

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _productService.DeleteProductAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Product deleted successfully!"
                : "Product not found.";
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting product.", ex);
            TempData["Error"] = "Failed to delete product. It may be referenced by existing lots.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Helper method to keep dropdown loading DRY across GET and POST actions
    private async Task PopulateDropdownsAsync(int? categoryId = null)
    {
        var categories = await _productService.GetCategoriesDropdownAsync();
        var subCategories = categoryId.HasValue && categoryId.Value > 0
            ? await _productService.GetSubCategoriesDropdownAsync(categoryId.Value)
            : await _productService.GetSubCategoriesDropdownAsync();

        ViewBag.Categories = new SelectList(categories, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Name), categoryId);
        ViewBag.SubCategories = new SelectList(subCategories, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Name));
    }
}
