using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs;

/// <summary>
/// DTO representing a Product Category for listing and detail pages.
/// </summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryDescription { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}

/// <summary>
/// Form DTO used when creating or editing a Product Category.
/// </summary>
public class CategoryFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Category Description")]
    public string? CategoryDescription { get; set; }

    public DateTime CreateAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdateAt { get; set; }
    public int? UpdatedBy { get; set; }
}

/// <summary>
/// DTO containing a category and all products that belong to it.
/// </summary>
public class CategoryDetailsDto
{
    public CategoryDto Category { get; set; } = new();
    public List<ProductDto> Products { get; set; } = new();
}
