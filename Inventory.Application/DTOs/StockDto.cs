using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs;

/// <summary>
/// DTO representing current stock levels for a Product.
/// </summary>
public class StockDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string SubCategoryName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime UpdateAt { get; set; }
}

/// <summary>
/// Form DTO used when adding or updating Stock quantities.
/// </summary>
public class StockFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a product.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a product.")]
    [Display(Name = "Product")]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be 0 or greater.")]
    public int Quantity { get; set; }
}
