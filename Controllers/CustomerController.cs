using Microsoft.AspNetCore.Mvc;
using inventory_management_system.Models;
using Microsoft.AspNetCore.Authorization;
using System.Text;

namespace inventory_management_system.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public CustomerController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Profile()
        {
            Employee employee = Getemployee();
            ViewBag.ProfileImageUrl = GetProfileImageUrl(employee.Email);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(IFormFile? profilePicture)
        {
            var employee = Getemployee();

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

            var safeEmail = ToSafeFileName(employee.Email);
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

        private Employee Getemployee() => new Employee
        {
            Id = 1,
            FullName = "Al Momen",
            Gender = "Male",
            Email = "almomen.dev@gmail.com",
            PhoneNumber = "820-885-3321",
            Address = "Dhaka, Bangladesh"
        };

        private string GetProfileImageUrl(string email)
        {
            var safeEmail = ToSafeFileName(email);
            var uploadsDirectory = Path.Combine(_environment.WebRootPath, "uploads", "profiles");

            if (!Directory.Exists(uploadsDirectory))
            {
                return "https://bootdey.com/img/Content/avatar/avatar7.png";
            }

            var imagePath = Directory
                .GetFiles(uploadsDirectory, $"{safeEmail}.*")
                .Select(Path.GetFileName)
                .FirstOrDefault();

            return imagePath == null
                ? "https://bootdey.com/img/Content/avatar/avatar7.png"
                : $"/uploads/profiles/{imagePath}";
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
}