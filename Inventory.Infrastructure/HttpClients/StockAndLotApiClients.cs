using System.Net.Http.Json;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;

namespace Inventory.Infrastructure.HttpClients;

/// <summary>
/// Typed HttpClient implementation of IStockService used by Inventory.Web.
/// </summary>
public class StockApiClient : IStockService
{
    private readonly HttpClient _httpClient;

    public StockApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<StockDto>> GetAllStocksAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<StockDto>>("api/stocks") ?? new List<StockDto>();
    }

    public async Task<StockDto?> GetStockByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/stocks/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<StockDto>();
    }

    public async Task<StockFormDto?> GetStockForEditAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/stocks/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<StockFormDto>();
    }

    public async Task<List<StockDto>> GetStockHistoryAsync(int productId)
    {
        return await _httpClient.GetFromJsonAsync<List<StockDto>>($"api/stocks/history/{productId}")
               ?? new List<StockDto>();
    }

    public async Task<StockDto> AddOrIncrementStockAsync(StockFormDto form)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/stocks", form);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StockDto>())!;
    }

    public async Task<StockDto?> UpdateStockAsync(StockFormDto form)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/stocks/{form.Id}", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<StockDto>();
    }

    public async Task<bool> DeleteStockAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/stocks/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DropdownItemDto>> GetProductsDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/stocks/dropdowns/products")
               ?? new List<DropdownItemDto>();
    }
}

/// <summary>
/// Typed HttpClient implementation of ILotService used by Inventory.Web.
/// </summary>
public class LotApiClient : ILotService
{
    private readonly HttpClient _httpClient;

    public LotApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<LotDto>> GetAllLotsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<LotDto>>("api/lots") ?? new List<LotDto>();
    }

    public async Task<LotDto?> GetLotByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/lots/{id}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LotDto>();
    }

    public async Task<LotDetailsPageDto?> GetLotDetailsPageAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/lots/{id}/details");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LotDetailsPageDto>();
    }

    public async Task<LotFormDto?> GetLotForEditAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/lots/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LotFormDto>();
    }

    public async Task<LotDto> CreateLotAsync(LotFormDto form)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/lots", form);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LotDto>())!;
    }

    public async Task<LotDto?> UpdateLotAsync(LotFormDto form)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/lots/{form.Id}", form);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LotDto>();
    }

    public async Task<bool> DeleteLotAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/lots/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ApproveLotAsync(int lotId, int approverId)
    {
        using var response = await _httpClient.PostAsync($"api/lots/{lotId}/approve?approverId={approverId}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RejectLotAsync(int lotId, int approverId)
    {
        using var response = await _httpClient.PostAsync($"api/lots/{lotId}/reject?approverId={approverId}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DropdownItemDto>> GetProductsDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/lots/dropdowns/products")
               ?? new List<DropdownItemDto>();
    }

    public async Task<List<DropdownItemDto>> GetEmployeesDropdownAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DropdownItemDto>>("api/lots/dropdowns/employees")
               ?? new List<DropdownItemDto>();
    }
}
