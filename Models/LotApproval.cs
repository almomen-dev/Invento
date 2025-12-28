namespace inventory_management_system.Models
{
    public class LotApproval
    {
        public int LotApproval_Id { get; set; }
        public Lots Lot_Id { get; set; }
        public DateTime Approval_Date { get; set; }
        public Employee Approver_Id { get; set; }
        public Employee Entered_Id { get; set; }
        public string Status { get; set; }
    }
}
