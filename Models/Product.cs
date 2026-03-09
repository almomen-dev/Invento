using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace inventory_management_system.Models
{
    public class Product: Auditable
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public string ProductCode { get; set; }
   

        public int SubCategoryId { get; set; }      
        public SubCategory? SubCategory { get; set; }

    }
}
