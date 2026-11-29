using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Handles business logic for Products and maps Domain entities to DTOs.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISubCategoryRepository _subCategoryRepository;
    private readonly IStockRepository _stockRepository;

    // Constructor Dependency Injection
    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ISubCategoryRepository subCategoryRepository,
        IStockRepository stockRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _subCategoryRepository = subCategoryRepository;
        _stockRepository = stockRepository;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var stocks = await _stockRepository.GetAllAsync();

        // Build a fast lookup dictionary: ProductId -> Quantity
        var stockByProductId = stocks
            .GroupBy(s => s.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.Quantity));

        return products
            .Select(p => DtoMapper.ToProductDto(p, stockByProductId.GetValueOrDefault(p.Id, 0)))
            .ToList();
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return null;
        }

        var stock = await _stockRepository.GetByProductIdAsync(id);
        return DtoMapper.ToProductDto(product, stock?.Quantity ?? 0);
    }

    public async Task<ProductFormDto?> GetProductForEditAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return null;
        }

        // Manual mapping from Product entity to ProductFormDto
        return new ProductFormDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            ProductCode = product.ProductCode,
            CategoryId = product.SubCategory?.CategoryId ?? 0,
            SubCategoryId = product.SubCategoryId,
            CreateAt = product.CreateAt,
            CreatedBy = product.CreatedBy,
            UpdateAt = product.UpdateAt,
            UpdatedBy = product.UpdatedBy
        };
    }

    public async Task<ProductDto> CreateProductAsync(ProductFormDto form)
    {
        // Manual mapping from form DTO to Domain Entity
        var entity = new Product
        {
            ProductName = form.ProductName.Trim(),
            ProductCode = form.ProductCode.Trim(),
            SubCategoryId = form.SubCategoryId,
            CreateAt = DateTime.UtcNow,
            UpdateAt = DateTime.UtcNow
        };

        var created = await _productRepository.AddAsync(entity);

        // Automatically initialize a zero-quantity stock record for the new product
        await _stockRepository.AddOrIncrementAsync(created.Id, 0);

        return DtoMapper.ToProductDto(created, 0);
    }

    public async Task<ProductDto?> UpdateProductAsync(ProductFormDto form)
    {
        var entity = new Product
        {
            Id = form.Id,
            ProductName = form.ProductName.Trim(),
            ProductCode = form.ProductCode.Trim(),
            SubCategoryId = form.SubCategoryId,
            UpdateAt = DateTime.UtcNow
        };

        var updated = await _productRepository.UpdateAsync(entity);
        if (updated == null)
        {
            return null;
        }

        var stock = await _stockRepository.GetByProductIdAsync(updated.Id);
        return DtoMapper.ToProductDto(updated, stock?.Quantity ?? 0);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _productRepository.DeleteAsync(id);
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

    public async Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync()
    {
        var subCategories = await _subCategoryRepository.GetAllAsync();
        return subCategories
            .Select(s => new DropdownItemDto
            {
                Id = s.Id,
                Name = s.SubCategoryName
            })
            .ToList();
    }

    public async Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync(int categoryId)
    {
        var subCategories = await _subCategoryRepository.GetByCategoryIdAsync(categoryId);
        return subCategories
            .Select(s => new DropdownItemDto
            {
                Id = s.Id,
                Name = s.SubCategoryName
            })
            .ToList();
    }
}
