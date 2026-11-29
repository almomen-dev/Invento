namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an incoming inventory batch (Lot) for a specific Product.
/// </summary>
public class Lot : Auditable
{
    public int Id { get; set; }

    // Foreign key linking to Product
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int LotNumber { get; set; }
    public DateTime EntryDate { get; set; }
    public string Status { get; set; } = "Pending";

    // Line-item pricing/quantity details and approval history for this lot
    public ICollection<LotDetail> LotDetails { get; set; } = new List<LotDetail>();
    public ICollection<LotApproval> LotApprovals { get; set; } = new List<LotApproval>();
}
