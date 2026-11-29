using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        return Ok(await _productService.GetAllProductsAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return product == null ? NotFound() : Ok(product);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<ActionResult<ProductFormDto>> GetForEdit(int id)
    {
        var form = await _productService.GetProductForEditAsync(id);
        return form == null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductFormDto form)
    {
        var created = await _productService.CreateProductAsync(form);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] ProductFormDto form)
    {
        form.Id = id;
        var updated = await _productService.UpdateProductAsync(form);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("dropdowns/categories")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetCategoriesDropdown()
    {
        return Ok(await _productService.GetCategoriesDropdownAsync());
    }

    [HttpGet("dropdowns/subcategories")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetSubCategoriesDropdown()
    {
        return Ok(await _productService.GetSubCategoriesDropdownAsync());
    }

    [HttpGet("dropdowns/subcategories/{categoryId:int}")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetSubCategoriesDropdownByCategory(int categoryId)
    {
        return Ok(await _productService.GetSubCategoriesDropdownAsync(categoryId));
    }
}
