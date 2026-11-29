namespace Inventory.Domain.Entities;

/// <summary>
/// Represents a user authorization role (for example, Admin, Manager, Staff).
/// </summary>
public class UserRole : Auditable
{
    public int Id { get; set; }
    public string? RoleName { get; set; }
    public string? Description { get; set; }
}
