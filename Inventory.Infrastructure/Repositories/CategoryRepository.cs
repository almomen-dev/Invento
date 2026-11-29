using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of ICategoryRepository.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly InventoryDbContext _db;

    public CategoryRepository(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductCategory>> GetAllAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task<ProductCategory?> GetByIdAsync(int id)
    {
        return await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _db.Categories.CountAsync();
    }

    public async Task<ProductCategory> AddAsync(ProductCategory category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<ProductCategory?> UpdateAsync(ProductCategory category)
    {
        var existing = await _db.Categories.FindAsync(category.Id);
        if (existing == null)
        {
            return null;
        }

        existing.CategoryName = category.CategoryName;
        existing.CategoryDescription = category.CategoryDescription;
        existing.UpdateAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Categories.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
