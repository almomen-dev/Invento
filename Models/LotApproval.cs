namespace inventory_management_system.Models
{
    public class LotApproval: Auditable
    {
        public int Id { get; set; }
        public Lots Lot { get; set; }
        public int LotId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public Employee Approver { get; set; }
        public int ApproverId { get; set; }
        public Employee Entered { get; set; }
        public int EnteredId { get; set; }
        public string Status { get; set; }
    }
}
