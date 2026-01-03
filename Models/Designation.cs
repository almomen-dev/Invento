namespace inventory_management_system.Models
{
    public class Designation : Auditable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
