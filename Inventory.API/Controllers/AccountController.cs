using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using System.Data.Common;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService) => _accountService = accountService;

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        try
        {
            var account = await _accountService.SignInAsync(request);
            if (account == null) return Unauthorized(new { message = "Email or password is incorrect." });
            return Ok(account);
        }
        catch (DbException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "The database is unavailable. Start MySQL and restart Inventory.API." });
        }
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
    {
        var changed = await _accountService.ChangePasswordAsync(request.UserId, request.CurrentPassword, request.NewPassword);
        if (!changed) return BadRequest(new { message = "Current password is incorrect." });
        return NoContent();
    }
}
