using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for ProductCategory entities.
/// </summary>
public interface ICategoryRepository
{
    Task<List<ProductCategory>> GetAllAsync();
    Task<ProductCategory?> GetByIdAsync(int id);
    Task<int> CountAsync();
    Task<ProductCategory> AddAsync(ProductCategory category);
    Task<ProductCategory?> UpdateAsync(ProductCategory category);
    Task<bool> DeleteAsync(int id);
}
