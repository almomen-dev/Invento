using System.ComponentModel.DataAnnotations;

namespace inventory_management_system.Models
{
    public class Products: Auditable
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public ProductCategories Category { get; set; }
        public int CategoryId { get; set; }
    }
}
