using System.Text;
using Inventory.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers;

/// <summary>
/// Manages customer/staff directory and profile image uploads using DTOs.
/// </summary>
[Authorize]
public class CustomerController : Controller
{
    private readonly IEmployeeProfileService _employeeProfileService;
    private readonly IWebHostEnvironment _environment;

    public CustomerController(
        IEmployeeProfileService employeeProfileService,
        IWebHostEnvironment environment)
    {
        _employeeProfileService = employeeProfileService;
        _environment = environment;
    }

    [Authorize(Roles = "System Administrator")]
    public async Task<IActionResult> Index()
    {
        var directory = await _employeeProfileService.GetAllEmployeesAsync();
        return View(directory);
    }

    public async Task<IActionResult> Profile()
    {
        var profile = await _employeeProfileService.GetFeaturedProfileAsync();
        ViewBag.ProfileImageUrl = GetProfileImageUrl(profile.Email);
        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(IFormFile? profilePicture)
    {
        var profile = await _employeeProfileService.GetFeaturedProfileAsync();

        if (profilePicture == null || profilePicture.Length == 0)
        {
            TempData["ProfilePictureError"] = "Please choose an image to upload.";
            return RedirectToAction(nameof(Profile));
        }

        var extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
        {
            TempData["ProfilePictureError"] = "Only JPG, PNG, or WEBP files are allowed.";
            return RedirectToAction(nameof(Profile));
        }

        var uploadsDirectory = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
        Directory.CreateDirectory(uploadsDirectory);

        var safeEmail = ToSafeFileName(profile.Email);
        var fileName = $"{safeEmail}{extension}";
        var filePath = Path.Combine(uploadsDirectory, fileName);

        var existingFiles = Directory.GetFiles(uploadsDirectory, $"{safeEmail}.*");
        foreach (var existingFile in existingFiles)
        {
            if (!string.Equals(existingFile, filePath, StringComparison.OrdinalIgnoreCase))
            {
                System.IO.File.Delete(existingFile);
            }
        }

        await using var stream = new FileStream(filePath, FileMode.Create);
        await profilePicture.CopyToAsync(stream);

        TempData["ProfilePictureSuccess"] = "Profile picture updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    private string GetProfileImageUrl(string email)
    {
        var safeEmail = ToSafeFileName(email);
        var uploadsDirectory = Path.Combine(_environment.WebRootPath, "uploads", "profiles");

        if (Directory.Exists(uploadsDirectory))
        {
            var imagePath = Directory
                .GetFiles(uploadsDirectory, $"{safeEmail}.*")
                .Select(Path.GetFileName)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(imagePath))
            {
                return $"/uploads/profiles/{imagePath}";
            }
        }

        return "/uploads/profiles/momen.png";
    }

    private static string ToSafeFileName(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            builder.Append(char.IsLetterOrDigit(ch) ? ch : '_');
        }
        return builder.ToString();
    }
}
