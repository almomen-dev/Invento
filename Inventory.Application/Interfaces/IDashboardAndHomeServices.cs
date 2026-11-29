using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for dashboard analytics, home page showcase, and directory profiles.
/// </summary>
public interface IDashboardService
{
    Task<DashboardDto> GetDashboardSummaryAsync();
}

public interface IHomeService
{
    Task<HomeDto> GetHomePageDataAsync();
}

public interface IEmployeeProfileService
{
    Task<List<EmployeeProfileDto>> GetAllEmployeesAsync();
    Task<EmployeeProfileDto> GetFeaturedProfileAsync();
}
