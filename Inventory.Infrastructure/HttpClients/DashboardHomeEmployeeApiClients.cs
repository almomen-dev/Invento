using System.Net.Http.Json;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;

namespace Inventory.Infrastructure.HttpClients;

/// <summary>
/// Typed HttpClient implementation of IDashboardService used by Inventory.Web.
/// </summary>
public class DashboardApiClient : IDashboardService
{
    private readonly HttpClient _httpClient;

    public DashboardApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DashboardDto> GetDashboardSummaryAsync()
    {
        return await _httpClient.GetFromJsonAsync<DashboardDto>("api/dashboard") ?? new DashboardDto();
    }
}

/// <summary>
/// Typed HttpClient implementation of IHomeService used by Inventory.Web.
/// </summary>
public class HomeApiClient : IHomeService
{
    private readonly HttpClient _httpClient;

    public HomeApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HomeDto> GetHomePageDataAsync()
    {
        return await _httpClient.GetFromJsonAsync<HomeDto>("api/home") ?? new HomeDto();
    }
}

/// <summary>
/// Typed HttpClient implementation of IEmployeeProfileService used by Inventory.Web.
/// </summary>
public class EmployeeApiClient : IEmployeeProfileService
{
    private readonly HttpClient _httpClient;

    public EmployeeApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<EmployeeProfileDto>> GetAllEmployeesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<EmployeeProfileDto>>("api/employees")
               ?? new List<EmployeeProfileDto>();
    }

    public async Task<EmployeeProfileDto> GetFeaturedProfileAsync()
    {
        return await _httpClient.GetFromJsonAsync<EmployeeProfileDto>("api/employees/featured")
               ?? new EmployeeProfileDto();
    }
}
