using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities;

/// <summary>
/// Stores quantity and unit/purchase pricing details for a Lot.
/// </summary>
public class LotDetail : Auditable
{
    public int Id { get; set; }

    public int LotId { get; set; }
    public Lot? Lot { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Unit_Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Parchase_Price { get; set; }

    public int Current_Stock { get; set; }
}
