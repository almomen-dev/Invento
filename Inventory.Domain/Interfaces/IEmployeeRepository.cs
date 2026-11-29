using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for Employee entities.
/// </summary>
public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
}
