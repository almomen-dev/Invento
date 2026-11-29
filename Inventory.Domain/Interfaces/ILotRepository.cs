using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

/// <summary>
/// Defines asynchronous database operations for Lot, LotDetail, and LotApproval entities.
/// </summary>
public interface ILotRepository
{
    Task<List<Lot>> GetAllAsync();
    Task<Lot?> GetByIdAsync(int id);
    Task<LotDetail?> GetDetailByLotIdAsync(int lotId);
    Task<List<LotApproval>> GetApprovalsByLotIdAsync(int lotId);
    Task<Lot> CreateWithDetailAsync(Lot lot, LotDetail lotDetail);
    Task<Lot?> UpdateWithDetailAsync(Lot lot, LotDetail lotDetail);
    Task<bool> DeleteAsync(int id);
    Task<bool> ApproveAsync(int lotId, int approverId);
    Task<bool> RejectAsync(int lotId, int approverId);
}
