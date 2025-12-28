namespace inventory_management_system.Models
{
    public class Products
    {
        public int Product_Id { get; set; }
        public string Product_Name { get; set; }
        public string Product_Code { get; set; }
        public ProductCategories Category_Id { get; set; }
    }
}
