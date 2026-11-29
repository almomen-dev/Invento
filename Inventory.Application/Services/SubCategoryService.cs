using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Handles business logic for SubCategories.
/// </summary>
public class SubCategoryService : ISubCategoryService
{
    private readonly ISubCategoryRepository _subCategoryRepository;
    private readonly ICategoryRepository _categoryRepository;

    public SubCategoryService(
        ISubCategoryRepository subCategoryRepository,
        ICategoryRepository categoryRepository)
    {
        _subCategoryRepository = subCategoryRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<SubCategoryDto>> GetAllSubCategoriesAsync()
    {
        var subCategories = await _subCategoryRepository.GetAllAsync();
        return subCategories.Select(DtoMapper.ToSubCategoryDto).ToList();
    }

    public async Task<SubCategoryFormDto?> GetSubCategoryForEditAsync(int id)
    {
        var subCategory = await _subCategoryRepository.GetByIdAsync(id);
        if (subCategory == null)
        {
            return null;
        }

        return new SubCategoryFormDto
        {
            Id = subCategory.Id,
            SubCategoryName = subCategory.SubCategoryName,
            CategoryId = subCategory.CategoryId
        };
    }

    public async Task<SubCategoryDto> CreateSubCategoryAsync(SubCategoryFormDto form)
    {
        var entity = new SubCategory
        {
            SubCategoryName = form.SubCategoryName.Trim(),
            CategoryId = form.CategoryId
        };

        var created = await _subCategoryRepository.AddAsync(entity);
        return DtoMapper.ToSubCategoryDto(created);
    }

    public async Task<SubCategoryDto?> UpdateSubCategoryAsync(SubCategoryFormDto form)
    {
        var entity = new SubCategory
        {
            Id = form.Id,
            SubCategoryName = form.SubCategoryName.Trim(),
            CategoryId = form.CategoryId
        };

        var updated = await _subCategoryRepository.UpdateAsync(entity);
        return updated == null ? null : DtoMapper.ToSubCategoryDto(updated);
    }

    public async Task<bool> DeleteSubCategoryAsync(int id)
    {
        return await _subCategoryRepository.DeleteAsync(id);
    }

    public async Task<List<DropdownItemDto>> GetCategoriesDropdownAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return categories
            .Select(c => new DropdownItemDto
            {
                Id = c.Id,
                Name = c.CategoryName ?? "Unnamed Category"
            })
            .ToList();
    }
}
