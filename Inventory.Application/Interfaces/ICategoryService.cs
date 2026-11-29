using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for managing Product Categories.
/// </summary>
public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDetailsDto?> GetCategoryDetailsAsync(int id);
    Task<CategoryFormDto?> GetCategoryForEditAsync(int id);
    Task<CategoryDto> CreateCategoryAsync(CategoryFormDto form);
    Task<CategoryDto?> UpdateCategoryAsync(CategoryFormDto form);
    Task<bool> DeleteCategoryAsync(int id);
}
