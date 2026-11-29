namespace Inventory.Application.DTOs;

/// <summary>
/// Simple key/value DTO used to populate select dropdowns in the Web layer
/// without coupling Application services to ASP.NET Core MVC types.
/// </summary>
public class DropdownItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
