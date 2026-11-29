using System.Net.Http.Json;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;

namespace Inventory.Infrastructure.HttpClients;

/// <summary>
/// Typed HttpClient implementation of IProductService used by Inventory.Web
/// to communicate with Inventory.API over HTTP.
/// </summary>
public class ProductApiClient : IProductService
{
    private readonly HttpClient _httpClient;

    public ProductApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products") ?? new List<ProductDto>();
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/products/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<ProductFormDto?> GetProductForEditAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/products/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ProductFormDto>();
    }

    public async Task<ProductDto> CreateProductAsync(ProductFormDto form)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/products", form);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
    }

    public async Task<ProductDto?> UpdateProductAsync(ProductFormDto form)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/products/{form.Id}", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/products/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DropdownItemDto>> GetCategoriesDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/products/dropdowns/categories")
               ?? new List<DropdownItemDto>();
    }

    public async Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/products/dropdowns/subcategories")
               ?? new List<DropdownItemDto>();
    }

    public async Task<List<DropdownItemDto>> GetSubCategoriesDropdownAsync(int categoryId)
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>($"api/products/dropdowns/subcategories/{categoryId}")
               ?? new List<DropdownItemDto>();
    }
}
