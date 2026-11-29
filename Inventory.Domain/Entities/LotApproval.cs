namespace Inventory.Domain.Entities;

/// <summary>
/// Tracks approval or rejection decisions made on a Lot by an Employee.
/// </summary>
public class LotApproval : Auditable
{
    public int Id { get; set; }

    public int LotId { get; set; }
    public Lot? Lot { get; set; }

    public DateTime ApprovalDate { get; set; }

    public int ApproverId { get; set; }
    public Employee? Approver { get; set; }

    public int EnteredId { get; set; }
    public Employee? Entered { get; set; }

    public string Status { get; set; } = string.Empty;
}
