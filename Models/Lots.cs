namespace inventory_management_system.Models
{
    public class Lots
    {
        public int Lot_Id { get; set; }
        public Products Product_Id { get; set; }
        public int Lot_Number { get; set; }
        public DateTime Entry_Date { get; set; }
        public string Status { get; set; }
    }
}
