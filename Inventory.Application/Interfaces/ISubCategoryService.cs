using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for managing SubCategories.
/// </summary>
public interface ISubCategoryService
{
    Task<List<SubCategoryDto>> GetAllSubCategoriesAsync();
    Task<SubCategoryFormDto?> GetSubCategoryForEditAsync(int id);
    Task<SubCategoryDto> CreateSubCategoryAsync(SubCategoryFormDto form);
    Task<SubCategoryDto?> UpdateSubCategoryAsync(SubCategoryFormDto form);
    Task<bool> DeleteSubCategoryAsync(int id);
    Task<List<DropdownItemDto>> GetCategoriesDropdownAsync();
}
