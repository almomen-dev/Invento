namespace Inventory.Domain.Entities;

/// <summary>
/// Base class inherited by domain entities that track creation, update, and soft-delete metadata.
/// </summary>
public class Auditable
{
    // UTC timestamp when the record was first created
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    // UTC timestamp when the record was last modified
    public DateTime UpdateAt { get; set; } = DateTime.UtcNow;

    // Optional UTC timestamp when the record was soft-deleted (null if active)
    public DateTime? DeleteAt { get; set; }

    // ID of the user who created, updated, or deleted this record
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public int? DeletedBy { get; set; }
}
