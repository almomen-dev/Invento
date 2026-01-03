namespace inventory_management_system.Models
{
    public class Lots: Auditable
    {
        public int Id { get; set; }
        public Products Product { get; set; }
        public int ProductId { get; set; }
        public int LotNumber { get; set; }
        public DateTime EntryDate { get; set; }
        public string Status { get; set; }
    }
}
