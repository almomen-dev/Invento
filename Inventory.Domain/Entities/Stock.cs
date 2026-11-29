namespace Inventory.Domain.Entities;

/// <summary>
/// Tracks the total current stock quantity for a single Product.
/// </summary>
public class Stock : Auditable
{
    public int Id { get; set; }

    // Foreign key linking to Product
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    // Current available units in inventory
    public int Quantity { get; set; }
}
