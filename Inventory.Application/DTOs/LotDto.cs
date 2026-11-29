using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs;

/// <summary>
/// DTO representing a Lot and its primary pricing/quantity summary.
/// </summary>
public class LotDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int LotNumber { get; set; }
    public DateTime EntryDate { get; set; }
    public string Status { get; set; } = "Pending";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int CurrentStock { get; set; }
}

/// <summary>
/// DTO representing a single approval or rejection entry in a Lot's audit trail.
/// </summary>
public class LotApprovalDto
{
    public int Id { get; set; }
    public int LotId { get; set; }
    public DateTime ApprovalDate { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public string EnteredByName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Combined DTO for the Lot Details page, showing lot summary and approval history.
/// </summary>
public class LotDetailsPageDto
{
    public LotDto Lot { get; set; } = new();
    public List<LotApprovalDto> Approvals { get; set; } = new();
}

/// <summary>
/// Form DTO used when creating or editing a Lot and its LotDetail together.
/// </summary>
public class LotFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a product.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a product.")]
    [Display(Name = "Product")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Lot number is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lot number must be positive.")]
    [Display(Name = "Lot Number")]
    public int LotNumber { get; set; }

    [Required(ErrorMessage = "Entry date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Entry Date")]
    public DateTime EntryDate { get; set; } = DateTime.Today;

    [Required]
    public string Status { get; set; } = "Pending";

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0.")]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Purchase price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Purchase price must be greater than 0.")]
    [Display(Name = "Purchase Price")]
    public decimal PurchasePrice { get; set; }
}
