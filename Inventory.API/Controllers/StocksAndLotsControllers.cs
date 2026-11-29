using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IStockService _stockService;

    public StocksController(IStockService stockService)
    {
        _stockService = stockService;
    }

    [HttpGet]
    public async Task<ActionResult<List<StockDto>>> GetAll()
    {
        return Ok(await _stockService.GetAllStocksAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StockDto>> GetById(int id)
    {
        var stock = await _stockService.GetStockByIdAsync(id);
        return stock == null ? NotFound() : Ok(stock);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<ActionResult<StockFormDto>> GetForEdit(int id)
    {
        var form = await _stockService.GetStockForEditAsync(id);
        return form == null ? NotFound() : Ok(form);
    }

    [HttpGet("history/{productId:int}")]
    public async Task<ActionResult<List<StockDto>>> GetHistory(int productId)
    {
        return Ok(await _stockService.GetStockHistoryAsync(productId));
    }

    [HttpPost]
    public async Task<ActionResult<StockDto>> AddOrIncrement([FromBody] StockFormDto form)
    {
        var stock = await _stockService.AddOrIncrementStockAsync(form);
        return Ok(stock);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StockDto>> Update(int id, [FromBody] StockFormDto form)
    {
        form.Id = id;
        var updated = await _stockService.UpdateStockAsync(form);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _stockService.DeleteStockAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("dropdowns/products")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetProductsDropdown()
    {
        return Ok(await _stockService.GetProductsDropdownAsync());
    }
}

[ApiController]
[Route("api/[controller]")]
public class LotsController : ControllerBase
{
    private readonly ILotService _lotService;

    public LotsController(ILotService lotService)
    {
        _lotService = lotService;
    }

    [HttpGet]
    public async Task<ActionResult<List<LotDto>>> GetAll()
    {
        return Ok(await _lotService.GetAllLotsAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LotDto>> GetById(int id)
    {
        var lot = await _lotService.GetLotByIdAsync(id);
        return lot == null ? NotFound() : Ok(lot);
    }

    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<LotDetailsPageDto>> GetDetails(int id)
    {
        var details = await _lotService.GetLotDetailsPageAsync(id);
        return details == null ? NotFound() : Ok(details);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<ActionResult<LotFormDto>> GetForEdit(int id)
    {
        var form = await _lotService.GetLotForEditAsync(id);
        return form == null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<ActionResult<LotDto>> Create([FromBody] LotFormDto form)
    {
        var created = await _lotService.CreateLotAsync(form);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LotDto>> Update(int id, [FromBody] LotFormDto form)
    {
        form.Id = id;
        var updated = await _lotService.UpdateLotAsync(form);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _lotService.DeleteLotAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, [FromQuery] int approverId = 1)
    {
        var approved = await _lotService.ApproveLotAsync(id, approverId);
        return approved ? Ok() : NotFound();
    }

    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromQuery] int approverId = 1)
    {
        var rejected = await _lotService.RejectLotAsync(id, approverId);
        return rejected ? Ok() : NotFound();
    }

    [HttpGet("dropdowns/products")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetProductsDropdown()
    {
        return Ok(await _lotService.GetProductsDropdownAsync());
    }

    [HttpGet("dropdowns/employees")]
    public async Task<ActionResult<List<DropdownItemDto>>> GetEmployeesDropdown()
    {
        return Ok(await _lotService.GetEmployeesDropdownAsync());
    }
}
