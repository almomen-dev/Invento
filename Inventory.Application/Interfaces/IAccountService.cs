using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

public interface IAccountService
{
    Task<LoginResultDto?> SignInAsync(LoginRequestDto request);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
}
