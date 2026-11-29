using System.Net.Http.Json;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;

namespace Inventory.Infrastructure.HttpClients;

/// <summary>
/// Typed HttpClient implementation of ICategoryService used by Inventory.Web.
/// </summary>
public class CategoryApiClient : ICategoryService
{
    private readonly HttpClient _httpClient;

    public CategoryApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories") ?? new List<CategoryDto>();
    }

    public async Task<CategoryDetailsDto?> GetCategoryDetailsAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/categories/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<CategoryDetailsDto>();
    }

    public async Task<CategoryFormDto?> GetCategoryForEditAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/categories/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<CategoryFormDto>();
    }

    public async Task<CategoryDto> CreateCategoryAsync(CategoryFormDto form)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/categories", form);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CategoryDto>())!;
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(CategoryFormDto form)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/categories/{form.Id}", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<CategoryDto>();
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/categories/{id}");
        return response.IsSuccessStatusCode;
    }
}

/// <summary>
/// Typed HttpClient implementation of ISubCategoryService used by Inventory.Web.
/// </summary>
public class SubCategoryApiClient : ISubCategoryService
{
    private readonly HttpClient _httpClient;

    public SubCategoryApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SubCategoryDto>> GetAllSubCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<SubCategoryDto>>("api/subcategories") ?? new List<SubCategoryDto>();
    }

    public async Task<SubCategoryFormDto?> GetSubCategoryForEditAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/subcategories/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<SubCategoryFormDto>();
    }

    public async Task<SubCategoryDto> CreateSubCategoryAsync(SubCategoryFormDto form)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/subcategories", form);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SubCategoryDto>())!;
    }

    public async Task<SubCategoryDto?> UpdateSubCategoryAsync(SubCategoryFormDto form)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/subcategories/{form.Id}", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<SubCategoryDto>();
    }

    public async Task<bool> DeleteSubCategoryAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/subcategories/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DropdownItemDto>> GetCategoriesDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/subcategories/dropdowns/categories")
               ?? new List<DropdownItemDto>();
    }
}
