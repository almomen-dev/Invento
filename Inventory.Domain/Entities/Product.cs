using System.ComponentModel.DataAnnotations;

namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an inventory product item belonging to a SubCategory.
/// </summary>
public class Product : Auditable
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public string ProductCode { get; set; } = string.Empty;

    // Foreign key linking to SubCategory
    public int SubCategoryId { get; set; }
    public SubCategory? SubCategory { get; set; }
}
