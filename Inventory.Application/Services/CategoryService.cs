using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Handles business logic for Product Categories.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IProductRepository productRepository)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
    }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return categories.Select(DtoMapper.ToCategoryDto).ToList();
    }

    public async Task<CategoryDetailsDto?> GetCategoryDetailsAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }

        var products = await _productRepository.GetByCategoryIdAsync(id);

        return new CategoryDetailsDto
        {
            Category = DtoMapper.ToCategoryDto(category),
            Products = products.Select(p => DtoMapper.ToProductDto(p)).ToList()
        };
    }

    public async Task<CategoryFormDto?> GetCategoryForEditAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }

        return new CategoryFormDto
        {
            Id = category.Id,
            CategoryName = category.CategoryName ?? string.Empty,
            CategoryDescription = category.CategoryDescription,
            CreateAt = category.CreateAt,
            CreatedBy = category.CreatedBy,
            UpdateAt = category.UpdateAt,
            UpdatedBy = category.UpdatedBy
        };
    }

    public async Task<CategoryDto> CreateCategoryAsync(CategoryFormDto form)
    {
        var entity = new ProductCategory
        {
            CategoryName = form.CategoryName.Trim(),
            CategoryDescription = form.CategoryDescription?.Trim(),
            CreateAt = DateTime.UtcNow,
            UpdateAt = DateTime.UtcNow
        };

        var created = await _categoryRepository.AddAsync(entity);
        return DtoMapper.ToCategoryDto(created);
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(CategoryFormDto form)
    {
        var entity = new ProductCategory
        {
            Id = form.Id,
            CategoryName = form.CategoryName.Trim(),
            CategoryDescription = form.CategoryDescription?.Trim(),
            UpdateAt = DateTime.UtcNow
        };

        var updated = await _categoryRepository.UpdateAsync(entity);
        return updated == null ? null : DtoMapper.ToCategoryDto(updated);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }
}
