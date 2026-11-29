using Inventory.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly InventoryDbContext _db;
    private readonly ILogger<HealthController> _logger;

    public HealthController(InventoryDbContext db, ILogger<HealthController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var databaseIsAvailable = await _db.Database.CanConnectAsync();

            if (!databaseIsAvailable)
            {
                return StatusCode(503, new { api = "running", database = "unavailable" });
            }

            return Ok(new { api = "running", database = "connected" });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Inventory API could not connect to its database.");
            return StatusCode(503, new { api = "running", database = "unavailable" });
        }
    }
}
