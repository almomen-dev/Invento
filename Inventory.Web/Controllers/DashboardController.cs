using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers;

/// <summary>
/// Displays the Admin Analytics Dashboard using DashboardDto fetched from Inventory.API.
/// </summary>
[Authorize(Roles = "System Administrator")]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly IAppLogger _logger;

    public DashboardController(IDashboardService dashboardService, IAppLogger logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboardDto = await _dashboardService.GetDashboardSummaryAsync();
            return View(dashboardDto);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to fetch Dashboard summary from Inventory.API.", ex);
            TempData["Error"] = ex switch
            {
                TaskCanceledException => "The Inventory API request timed out. Check that MySQL is responding.",
                HttpRequestException httpException when httpException.StatusCode.HasValue =>
                    $"Inventory.API returned HTTP {(int)httpException.StatusCode.Value}. Check the API and database logs.",
                HttpRequestException => "Could not reach Inventory.API at http://localhost:5150. Start the API and Web projects together.",
                _ => "Could not load inventory data. Check the API and database logs."
            };
            return View(new DashboardDto());
        }
    }
}
