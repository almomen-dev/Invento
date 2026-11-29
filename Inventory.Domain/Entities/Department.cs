namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an organizational department.
/// </summary>
public class Department : Auditable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
