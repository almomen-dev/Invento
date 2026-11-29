using Inventory.Application.DTOs;

namespace Inventory.Web.Models;

public class ProductCardViewModel
{
    public ProductDto Product { get; set; } = new();
    public string ContextLabel { get; set; } = string.Empty;
}
