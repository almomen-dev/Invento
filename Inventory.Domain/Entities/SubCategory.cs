namespace Inventory.Domain.Entities;

/// <summary>
/// Represents a sub-category belonging to a parent ProductCategory.
/// </summary>
public class SubCategory
{
    public int Id { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;

    // Foreign key linking to ProductCategory
    public int CategoryId { get; set; }
    public ProductCategory? Category { get; set; }
}
