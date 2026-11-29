using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IStockRepository.
/// </summary>
public class StockRepository : IStockRepository
{
    private readonly InventoryDbContext _db;

    public StockRepository(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Stock>> GetAllAsync()
    {
        return await _db.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .OrderBy(s => s.Quantity)
            .ToListAsync();
    }

    public async Task<Stock?> GetByIdAsync(int id)
    {
        return await _db.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Stock?> GetByProductIdAsync(int productId)
    {
        return await _db.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.ProductId == productId);
    }

    public async Task<List<Stock>> GetHistoryByProductIdAsync(int productId)
    {
        return await _db.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .Where(s => s.ProductId == productId)
            .OrderByDescending(s => s.UpdateAt)
            .ToListAsync();
    }

    public async Task<List<Stock>> GetLowStockAsync(int threshold)
    {
        return await _db.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .Where(s => s.Quantity < threshold)
            .OrderBy(s => s.Quantity)
            .ToListAsync();
    }

    public async Task<int> GetTotalQuantityAsync()
    {
        return await _db.Stocks.SumAsync(s => (int?)s.Quantity) ?? 0;
    }

    public async Task<int> GetTotalQuantityByCategoryIdAsync(int categoryId)
    {
        return await _db.Stocks
            .Where(s => s.Product != null
                     && s.Product.SubCategory != null
                     && s.Product.SubCategory.CategoryId == categoryId)
            .SumAsync(s => (int?)s.Quantity) ?? 0;
    }

    public async Task<Stock> AddOrIncrementAsync(int productId, int quantityToAdd)
    {
        var existing = await _db.Stocks.FirstOrDefaultAsync(s => s.ProductId == productId);
        if (existing != null)
        {
            existing.Quantity = Math.Max(0, existing.Quantity + quantityToAdd);
            existing.UpdateAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return await GetByIdAsync(existing.Id) ?? existing;
        }

        var stock = new Stock
        {
            ProductId = productId,
            Quantity = Math.Max(0, quantityToAdd),
            CreateAt = DateTime.UtcNow,
            UpdateAt = DateTime.UtcNow,
            CreatedBy = 1
        };

        _db.Stocks.Add(stock);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(stock.Id) ?? stock;
    }

    public async Task<Stock?> UpdateAsync(Stock stock)
    {
        var existing = await _db.Stocks.FindAsync(stock.Id);
        if (existing == null)
        {
            return null;
        }

        existing.Quantity = stock.Quantity;
        existing.UpdateAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(existing.Id) ?? existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Stocks.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Stocks.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _db.Stocks.AnyAsync(s => s.Id == id);
    }
}
