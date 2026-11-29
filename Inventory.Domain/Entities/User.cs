namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an application user account.
/// </summary>
public class User : Auditable
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public int RoleId { get; set; }
    public UserRole? Role { get; set; }
}
