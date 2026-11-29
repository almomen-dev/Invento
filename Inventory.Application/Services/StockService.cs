using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Handles business logic for inventory Stock records.
/// </summary>
public class StockService : IStockService
{
    private readonly IStockRepository _stockRepository;
    private readonly IProductRepository _productRepository;

    public StockService(
        IStockRepository stockRepository,
        IProductRepository productRepository)
    {
        _stockRepository = stockRepository;
        _productRepository = productRepository;
    }

    public async Task<List<StockDto>> GetAllStocksAsync()
    {
        var stocks = await _stockRepository.GetAllAsync();
        return stocks.Select(DtoMapper.ToStockDto).ToList();
    }

    public async Task<StockDto?> GetStockByIdAsync(int id)
    {
        var stock = await _stockRepository.GetByIdAsync(id);
        return stock == null ? null : DtoMapper.ToStockDto(stock);
    }

    public async Task<StockFormDto?> GetStockForEditAsync(int id)
    {
        var stock = await _stockRepository.GetByIdAsync(id);
        if (stock == null)
        {
            return null;
        }

        return new StockFormDto
        {
            Id = stock.Id,
            ProductId = stock.ProductId,
            ProductName = stock.Product?.ProductName ?? "Unknown Product",
            Quantity = stock.Quantity
        };
    }

    public async Task<List<StockDto>> GetStockHistoryAsync(int productId)
    {
        var history = await _stockRepository.GetHistoryByProductIdAsync(productId);
        return history.Select(DtoMapper.ToStockDto).ToList();
    }

    public async Task<StockDto> AddOrIncrementStockAsync(StockFormDto form)
    {
        var stock = await _stockRepository.AddOrIncrementAsync(form.ProductId, form.Quantity);
        return DtoMapper.ToStockDto(stock);
    }

    public async Task<StockDto?> UpdateStockAsync(StockFormDto form)
    {
        var entity = new Stock
        {
            Id = form.Id,
            ProductId = form.ProductId,
            Quantity = form.Quantity,
            UpdateAt = DateTime.UtcNow
        };

        var updated = await _stockRepository.UpdateAsync(entity);
        return updated == null ? null : DtoMapper.ToStockDto(updated);
    }

    public async Task<bool> DeleteStockAsync(int id)
    {
        return await _stockRepository.DeleteAsync(id);
    }

    public async Task<List<DropdownItemDto>> GetProductsDropdownAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products
            .Select(p => new DropdownItemDto
            {
                Id = p.Id,
                Name = p.ProductName
            })
            .ToList();
    }
}
