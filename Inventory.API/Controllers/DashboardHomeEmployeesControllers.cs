using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetSummary()
    {
        return Ok(await _dashboardService.GetDashboardSummaryAsync());
    }
}

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly IHomeService _homeService;

    public HomeController(IHomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpGet]
    public async Task<ActionResult<HomeDto>> GetHomeData()
    {
        return Ok(await _homeService.GetHomePageDataAsync());
    }
}

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeProfileService _employeeProfileService;

    public EmployeesController(IEmployeeProfileService employeeProfileService)
    {
        _employeeProfileService = employeeProfileService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeProfileDto>>> GetAll()
    {
        return Ok(await _employeeProfileService.GetAllEmployeesAsync());
    }

    [HttpGet("featured")]
    public async Task<ActionResult<EmployeeProfileDto>> GetFeatured()
    {
        return Ok(await _employeeProfileService.GetFeaturedProfileAsync());
    }
}
