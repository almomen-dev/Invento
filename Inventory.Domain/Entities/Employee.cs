namespace Inventory.Domain.Entities;

/// <summary>
/// Represents an employee/staff profile in the organization.
/// </summary>
public class Employee : Auditable
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateofBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; }
    public bool IsActive { get; set; }

    public int UserId { get; set; }
    public User? Users { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Designation? Designation { get; set; }
}
