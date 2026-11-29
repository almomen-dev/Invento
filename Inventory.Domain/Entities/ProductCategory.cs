namespace Inventory.Domain.Entities;

/// <summary>
/// Represents a top-level product category (for example, Electronics or Furniture).
/// </summary>
public class ProductCategory : Auditable
{
    public int Id { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryDescription { get; set; }
}
