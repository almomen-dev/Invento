namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an employee job title or designation.
/// </summary>
public class Designation : Auditable
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
