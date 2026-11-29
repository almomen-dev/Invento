using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for managing Products.
/// Always accepts and returns DTOs, never Domain Entities.
/// </summary>
public interface IProductService
{
    Task<List<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductFormDto?> GetProductForEditAsync(int id);
    Task<ProductDto> CreateProductAsync(ProductFormDto form);
    Task<ProductDto?> UpdateProductAsync(ProductFormDto form);
    Task<bool> DeleteProductAsync(int id);

    // Dropdown data helpers
    Task<List<DropdownItemDto>> GetCategoriesDropdownAsync();
    Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync();
    Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync(int categoryId);
}
