using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for managing inventory Stock levels.
/// </summary>
public interface IStockService
{
    Task<List<StockDto>> GetAllStocksAsync();
    Task<StockDto?> GetStockByIdAsync(int id);
    Task<StockFormDto?> GetStockForEditAsync(int id);
    Task<List<StockDto>> GetStockHistoryAsync(int productId);
    Task<StockDto> AddOrIncrementStockAsync(StockFormDto form);
    Task<StockDto?> UpdateStockAsync(StockFormDto form);
    Task<bool> DeleteStockAsync(int id);
    Task<List<DropdownItemDto>> GetProductsDropdownAsync();
}
