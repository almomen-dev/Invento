using System.Security.Claims;
using Inventory.Application.DTOs;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers;

/// <summary>
/// Handles user sign-in, registration preview, profile password management, and sign-out.
/// </summary>
public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Email and password are required.");
            return View();
        }

        LoginResultDto? account;
        try
        {
            var response = await _httpClientFactory.CreateClient("InventoryApi")
                .PostAsJsonAsync("api/account/login", new LoginRequestDto { Email = email, Password = password });
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
                return View();
            }

            response.EnsureSuccessStatusCode();
            account = await response.Content.ReadFromJsonAsync<LoginResultDto>();
        }
        catch (HttpRequestException exception) when (exception.StatusCode.HasValue)
        {
            var message = exception.StatusCode == HttpStatusCode.ServiceUnavailable
                ? "Inventory.API is running, but it cannot reach the database. Start MySQL and restart the API."
                : $"Inventory.API returned HTTP {(int)exception.StatusCode.Value}. Check the API output for details.";
            ModelState.AddModelError(string.Empty, message);
            return View();
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Could not connect to Inventory.API. Start the API project and try again.");
            return View();
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, "The sign-in request timed out. Check the API and database, then try again.");
            return View();
        }

        if (account == null)
        {
            ModelState.AddModelError(string.Empty, "The account service returned an invalid response.");
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.UserId.ToString()),
            new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Email, account.Email),
            new(ClaimTypes.Role, account.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = rememberMe
            });

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public IActionResult Profile()
    {
        var dto = new ProfileDto
        {
            Username = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = User.FindFirstValue(ClaimTypes.Role) ?? "User"
        };

        return View(dto);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(string? currentPassword, string? newPassword, string? confirmPassword)
    {
        var dto = new ProfileDto
        {
            Username = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = User.FindFirstValue(ClaimTypes.Role) ?? "User",
            CurrentPassword = currentPassword,
            NewPassword = newPassword,
            ConfirmPassword = confirmPassword
        };

        if (string.IsNullOrWhiteSpace(currentPassword))
        {
            ModelState.AddModelError(nameof(dto.CurrentPassword), "Current password is required.");
            return View(dto);
        }

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            ModelState.AddModelError(nameof(dto.NewPassword), "New password is required.");
            return View(dto);
        }

        if (dto.NewPassword != dto.ConfirmPassword)
        {
            ModelState.AddModelError(nameof(dto.ConfirmPassword), "Password confirmation does not match.");
            return View(dto);
        }

        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var response = await _httpClientFactory.CreateClient("InventoryApi").PostAsJsonAsync(
                "api/account/change-password",
                new ChangePasswordRequestDto
                {
                    UserId = userId,
                    CurrentPassword = currentPassword,
                    NewPassword = newPassword ?? string.Empty
                });

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(nameof(dto.CurrentPassword), "Current password is incorrect.");
                return View(dto);
            }
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Could not connect to Inventory.API. Password was not changed.");
            return View(dto);
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, "The request timed out. Password was not changed.");
            return View(dto);
        }

        TempData["ProfileSuccess"] = "Password updated successfully.";
        dto.CurrentPassword = string.Empty;
        dto.NewPassword = string.Empty;
        dto.ConfirmPassword = string.Empty;

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }
}
