namespace Inventory.Application.DTOs;

/// <summary>
/// DTO holding all KPI metrics, chart datasets, and alerts for the Admin Dashboard.
/// </summary>
public class DashboardDto
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int TotalSubCategories { get; set; }
    public int TotalStock { get; set; }

    public List<ProductDto> RecentProducts { get; set; } = new();
    public List<string> CategoryNames { get; set; } = new();
    public List<int> CategoryProductCounts { get; set; } = new();
    public List<int> CategoryStockCounts { get; set; } = new();
    public List<StockDto> LowStockProducts { get; set; } = new();
}

/// <summary>
/// DTO holding categories and products for the Home landing page.
/// </summary>
public class HomeDto
{
    public List<ProductDto> Products { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
    public int TotalStockUnits { get; set; }
}

/// <summary>
/// DTO for the Account Profile and Password Update view.
/// </summary>
public class ProfileDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
    public string? ConfirmPassword { get; set; }
}

/// <summary>
/// DTO for displaying an Employee/Customer profile in the Web layer.
/// </summary>
public class EmployeeProfileDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
