using System.Security.Cryptography;
using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Services;

/// <summary>Checks login details against active accounts in the database.</summary>
public class AccountService : IAccountService
{
    private readonly InventoryDbContext _db;

    public AccountService(InventoryDbContext db) => _db = db;

    public async Task<LoginResultDto?> SignInAsync(LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users
            .Include(account => account.Role)
            .FirstOrDefaultAsync(account => account.Email.ToLower() == email && account.IsActive);

        if (user == null || !PasswordHash.Verify(request.Password, user.Password))
        {
            return null;
        }

        return new LoginResultDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role?.RoleName ?? "Employee"
        };
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _db.Users.FirstOrDefaultAsync(account => account.Id == userId && account.IsActive);
        if (user == null || !PasswordHash.Verify(currentPassword, user.Password)) return false;
        user.Password = PasswordHash.Create(newPassword);
        user.UpdateAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }
}

/// <summary>Stores passwords with PBKDF2 and a unique random salt.</summary>
public static class PasswordHash
{
    private const int Iterations = 210_000;

    public static string Create(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string savedValue)
    {
        var parts = savedValue.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" ||
            !int.TryParse(parts[1], out var iterations) || iterations < 100_000)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
