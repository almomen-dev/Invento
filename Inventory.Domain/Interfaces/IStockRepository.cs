using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for Stock entities.
/// </summary>
public interface IStockRepository
{
    Task<List<Stock>> GetAllAsync();
    Task<Stock?> GetByIdAsync(int id);
    Task<Stock?> GetByProductIdAsync(int productId);
    Task<List<Stock>> GetHistoryByProductIdAsync(int productId);
    Task<List<Stock>> GetLowStockAsync(int threshold);
    Task<int> GetTotalQuantityAsync();
    Task<int> GetTotalQuantityByCategoryIdAsync(int categoryId);
    Task<Stock> AddOrIncrementAsync(int productId, int quantityToAdd);
    Task<Stock?> UpdateAsync(Stock stock);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
