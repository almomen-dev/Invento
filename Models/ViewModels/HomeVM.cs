using inventory_management_system.Models;

namespace inventory_management_system.Models.ViewModels
{
    public class HomeVM
    {
        public List<Product> Products { get; set; }
        public List<ProductCategory> Categories { get; set; }
    }
}