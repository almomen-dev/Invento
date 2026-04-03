using inventory_management_system.Models;

public class SubCategory
{
    public int Id { get; set; }
    public string SubCategoryName { get; set; }
    public ProductCategory? Category { get; set; }
    public int CategoryId { get; set; }  

     
}
