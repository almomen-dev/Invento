using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        return Ok(await _categoryService.GetAllCategoriesAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDetailsDto>> GetDetails(int id)
    {
        var details = await _categoryService.GetCategoryDetailsAsync(id);
        return details == null ? NotFound() : Ok(details);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<ActionResult<CategoryFormDto>> GetForEdit(int id)
    {
        var form = await _categoryService.GetCategoryForEditAsync(id);
        return form == null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryFormDto form)
    {
        var created = await _categoryService.CreateCategoryAsync(form);
        return CreatedAtAction(nameof(GetDetails), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryFormDto form)
    {
        form.Id = id;
        var updated = await _categoryService.UpdateCategoryAsync(form);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.DeleteCategoryAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}

[ApiController]
[Route("api/[controller]")]
public class SubCategoriesController : ControllerBase
{
    private readonly ISubCategoryService _subCategoryService;

    public SubCategoriesController(ISubCategoryService subCategoryService)
    {
        _subCategoryService = subCategoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<SubCategoryDto>>> GetAll()
    {
        return Ok(await _subCategoryService.GetAllSubCategoriesAsync());
    }

    [HttpGet("{id:int}/edit")]
    public async Task<ActionResult<SubCategoryFormDto>> GetForEdit(int id)
    {
        var form = await _subCategoryService.GetSubCategoryForEditAsync(id);
        return form == null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<ActionResult<SubCategoryDto>> Create([FromBody] SubCategoryFormDto form)
    {
        var created = await _subCategoryService.CreateSubCategoryAsync(form);
        return Ok(created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SubCategoryDto>> Update(int id, [FromBody] SubCategoryFormDto form)
    {
        form.Id = id;
        var updated = await _subCategoryService.UpdateSubCategoryAsync(form);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _subCategoryService.DeleteSubCategoryAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("dropdowns/categories")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetCategoriesDropdown()
    {
        return Ok(await _subCategoryService.GetCategoriesDropdownAsync());
    }
}
