using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

/// <summary>
/// Application service contract for managing Product Lots and approvals.
/// </summary>
public interface ILotService
{
    Task<List<LotDto>> GetAllLotsAsync();
    Task<LotDto?> GetLotByIdAsync(int id);
    Task<LotDetailsPageDto?> GetLotDetailsPageAsync(int id);
    Task<LotFormDto?> GetLotForEditAsync(int id);
    Task<LotDto> CreateLotAsync(LotFormDto form);
    Task<LotDto?> UpdateLotAsync(LotFormDto form);
    Task<bool> DeleteLotAsync(int id);
    Task<bool> ApproveLotAsync(int lotId, int approverId);
    Task<bool> RejectLotAsync(int lotId, int approverId);
    Task<List<DropdownItemDto>> GetProductsDropdownAsync();
    Task<List<DropdownItemDto>> GetEmployeesDropdownAsync();
}
