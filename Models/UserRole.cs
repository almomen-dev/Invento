namespace inventory_management_system.Models
{
    public class UserRole : Auditable
    {
        public int Id { get; set; }
        public string? RoleName { get; set; }
        public string? Description { get; set; }
    }
}
