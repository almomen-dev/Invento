using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs;

/// <summary>
/// DTO representing a SubCategory with its parent Category name.
/// </summary>
public class SubCategoryDto
{
    public int Id { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

/// <summary>
/// Form DTO used when creating or editing a SubCategory.
/// </summary>
public class SubCategoryFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "SubCategory name is required.")]
    [Display(Name = "SubCategory Name")]
    public string SubCategoryName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
}
