namespace inventory_management_system.Models
{
    public class Stock: Auditable
    {
        public int Id { get; set; }
        public Products Product { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
