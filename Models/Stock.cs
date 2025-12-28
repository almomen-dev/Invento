namespace inventory_management_system.Models
{
    public class Stock
    {
        public int Stock_Id { get; set; }
        public Products Product_Id { get; set; }
        public int Quantity { get; set; }
    }
}
