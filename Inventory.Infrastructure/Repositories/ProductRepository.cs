using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IProductRepository.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _db;

    public ProductRepository(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Product>> GetByCategoryIdAsync(int categoryId)
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .Where(p => p.SubCategory != null && p.SubCategory.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Product>> GetRecentAsync(int count)
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.SubCategory)
                .ThenInclude(sc => sc!.Category)
            .OrderByDescending(p => p.Id)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> CountAsync()
    {
        return await _db.Products.CountAsync();
    }

    public async Task<int> CountByCategoryIdAsync(int categoryId)
    {
        return await _db.Products
            .CountAsync(p => p.SubCategory != null && p.SubCategory.CategoryId == categoryId);
    }

    public async Task<Product> AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        // Reload navigation properties so the caller gets full category info
        return await GetByIdAsync(product.Id) ?? product;
    }

    public async Task<Product?> UpdateAsync(Product product)
    {
        var existing = await _db.Products.FindAsync(product.Id);
        if (existing == null)
        {
            return null;
        }

        existing.ProductName = product.ProductName;
        existing.ProductCode = product.ProductCode;
        existing.SubCategoryId = product.SubCategoryId;
        existing.UpdateAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(existing.Id) ?? existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            return false;
        }

        // Remove any stock records tied to this product first
        var stocks = await _db.Stocks.Where(s => s.ProductId == id).ToListAsync();
        if (stocks.Count > 0)
        {
            _db.Stocks.RemoveRange(stocks);
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }
}
