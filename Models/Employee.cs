namespace inventory_management_system.Models
{
    public class Employee: Auditable
    {
        public int Id { get; set; }

        public string FullName { get; set; } 
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public DateTime DateofBirth { get; set; }
        public string Address { get; set; }
        public DateTime JoinDate { get; set; }
        public bool IsActive { get; set; }
        public User? Users { get; set; }
        public int UserId { get; set; }
        public Department Department { get; set; }
        public int DepartmentId { get; set; }

        public Designation Designation { get; set; }

    }
}
