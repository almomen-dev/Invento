namespace inventory_management_system.Models
{
    public class LotDetails
    {
        public int LotDetails_Id { get; set; }
        public Lots Lot_Id { get; set; }
        public Products Product { get; set; }
        public int Quantity { get; set; }
        public decimal Unit_Price { get; set; }
        public decimal Parchase_Price { get; set; }
        public int Current_Stock { get; set; }
    }
}
