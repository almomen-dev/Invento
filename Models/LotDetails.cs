namespace inventory_management_system.Models
{
    public class LotDetails: Auditable
    {
        public int Id { get; set; }
        public Lots? Lot { get; set; }
        public int LotId { get; set; }
        public Products? Product { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Unit_Price { get; set; }
        public decimal Parchase_Price { get; set; }
        public int Current_Stock { get; set; }
    }
}
