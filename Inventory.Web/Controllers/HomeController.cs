using System.Diagnostics;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Interfaces;
using Inventory.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers;

/// <summary>
/// Serves the main Inventory Storefront/Catalog landing page via Inventory.API.
/// </summary>
[Authorize]
public class HomeController : Controller
{
    private readonly IHomeService _homeService;
    private readonly IAppLogger _logger;

    public HomeController(IHomeService homeService, IAppLogger logger)
    {
        _homeService = homeService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _homeService.GetHomePageDataAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to fetch Home data from Inventory.API.", ex);
            TempData["Error"] = ex switch
            {
                TaskCanceledException => "The Inventory API request timed out. Check that MySQL is responding.",
                HttpRequestException httpException when httpException.StatusCode.HasValue =>
                    $"Inventory.API returned HTTP {(int)httpException.StatusCode.Value}. Check the API and database logs.",
                HttpRequestException => "Inventory.API is still starting. Check that its background process is running.",
                _ => "Could not load inventory data. Check the API and database logs."
            };
            return View(new HomeDto());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
