using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs;

/// <summary>
/// Read-only DTO representing a Product along with its category and stock summary.
/// Controllers receive this DTO instead of the Domain Product entity.
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int SubCategoryId { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public int? CreatedBy { get; set; }
}

/// <summary>
/// Form DTO used when creating or editing a Product in MVC views.
/// </summary>
public class ProductFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [Display(Name = "Product Name")]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product code is required.")]
    [Display(Name = "Product Code")]
    public string ProductCode { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Please select a subcategory.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a subcategory.")]
    [Display(Name = "SubCategory")]
    public int SubCategoryId { get; set; }

    // Audit metadata preserved for display on the Edit screen
    public DateTime CreateAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdateAt { get; set; }
    public int? UpdatedBy { get; set; }
}
