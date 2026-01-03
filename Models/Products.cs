namespace inventory_management_system.Models
{
    public class Products: Auditable
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public ProductCategories Category { get; set; }
        public int CategoryId { get; set; }
    }
}
