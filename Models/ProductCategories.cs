namespace inventory_management_system.Models
{
    public class ProductCategories: Auditable
    {
        public int Id { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
    }
}
