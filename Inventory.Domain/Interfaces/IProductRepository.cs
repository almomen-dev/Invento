using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for Product entities.
/// Implemented in the Infrastructure layer using EF Core.
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetByCategoryIdAsync(int categoryId);
    Task<List<Product>> GetRecentAsync(int count);
    Task<int> CountAsync();
    Task<int> CountByCategoryIdAsync(int categoryId);
    Task<Product> AddAsync(Product product);
    Task<Product?> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
