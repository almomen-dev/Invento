using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of ISubCategoryRepository.
/// </summary>
public class SubCategoryRepository : ISubCategoryRepository
{
    private readonly InventoryDbContext _db;

    public SubCategoryRepository(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<List<SubCategory>> GetAllAsync()
    {
        return await _db.SubCategories
            .AsNoTracking()
            .Include(s => s.Category)
            .OrderBy(s => s.SubCategoryName)
            .ToListAsync();
    }

    public async Task<List<SubCategory>> GetByCategoryIdAsync(int categoryId)
    {
        return await _db.SubCategories
            .AsNoTracking()
            .Include(s => s.Category)
            .Where(s => s.CategoryId == categoryId)
            .OrderBy(s => s.SubCategoryName)
            .ToListAsync();
    }

    public async Task<SubCategory?> GetByIdAsync(int id)
    {
        return await _db.SubCategories
            .AsNoTracking()
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _db.SubCategories.CountAsync();
    }

    public async Task<SubCategory> AddAsync(SubCategory subCategory)
    {
        _db.SubCategories.Add(subCategory);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(subCategory.Id) ?? subCategory;
    }

    public async Task<SubCategory?> UpdateAsync(SubCategory subCategory)
    {
        var existing = await _db.SubCategories.FindAsync(subCategory.Id);
        if (existing == null)
        {
            return null;
        }

        existing.SubCategoryName = subCategory.SubCategoryName;
        existing.CategoryId = subCategory.CategoryId;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(existing.Id) ?? existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.SubCategories.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.SubCategories.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
