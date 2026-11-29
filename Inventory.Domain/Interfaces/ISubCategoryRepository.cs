using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for SubCategory entities.
/// </summary>
public interface ISubCategoryRepository
{
    Task<List<SubCategory>> GetAllAsync();
    Task<List<SubCategory>> GetByCategoryIdAsync(int categoryId);
    Task<SubCategory?> GetByIdAsync(int id);
    Task<int> CountAsync();
    Task<SubCategory> AddAsync(SubCategory subCategory);
    Task<SubCategory?> UpdateAsync(SubCategory subCategory);
    Task<bool> DeleteAsync(int id);
}
