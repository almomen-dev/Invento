using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of ILotRepository, wrapping multi-table Lot + Stock updates in transactions.
/// </summary>
public class LotRepository : ILotRepository
{
    private readonly InventoryDbContext _db;

    public LotRepository(InventoryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Lot>> GetAllAsync()
    {
        return await _db.Lots
            .AsNoTracking()
            .Include(l => l.Product)
            .Include(l => l.LotDetails)
            .Include(l => l.LotApprovals)
            .OrderByDescending(l => l.EntryDate)
            .ToListAsync();
    }

    public async Task<Lot?> GetByIdAsync(int id)
    {
        return await _db.Lots
            .AsNoTracking()
            .Include(l => l.Product)
            .Include(l => l.LotDetails)
            .Include(l => l.LotApprovals)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<LotDetail?> GetDetailByLotIdAsync(int lotId)
    {
        return await _db.LotDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(ld => ld.LotId == lotId);
    }

    public async Task<List<LotApproval>> GetApprovalsByLotIdAsync(int lotId)
    {
        return await _db.LotApprovals
            .AsNoTracking()
            .Include(la => la.Approver)
            .Include(la => la.Entered)
            .Where(la => la.LotId == lotId)
            .OrderByDescending(la => la.ApprovalDate)
            .ToListAsync();
    }

    public async Task<Lot> CreateWithDetailAsync(Lot lot, LotDetail lotDetail)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            lot.CreateAt = DateTime.UtcNow;
            lot.UpdateAt = DateTime.UtcNow;
            lot.CreatedBy = 1;
            lot.Status = string.IsNullOrWhiteSpace(lot.Status) ? "Pending" : lot.Status;

            _db.Lots.Add(lot);
            await _db.SaveChangesAsync();

            lotDetail.LotId = lot.Id;
            lotDetail.ProductId = lot.ProductId;
            lotDetail.Current_Stock = lotDetail.Quantity;
            lotDetail.CreateAt = DateTime.UtcNow;
            lotDetail.UpdateAt = DateTime.UtcNow;
            lotDetail.CreatedBy = 1;

            _db.LotDetails.Add(lotDetail);
            await AdjustStockInternalAsync(lot.ProductId, lotDetail.Quantity);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(lot.Id) ?? lot;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Lot?> UpdateWithDetailAsync(Lot lot, LotDetail lotDetail)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var existingLot = await _db.Lots.FindAsync(lot.Id);
            var existingDetail = await _db.LotDetails.FirstOrDefaultAsync(ld => ld.LotId == lot.Id);

            if (existingLot == null || existingDetail == null)
            {
                return null;
            }

            var quantityDifference = lotDetail.Quantity - existingDetail.Quantity;

            existingLot.ProductId = lot.ProductId;
            existingLot.LotNumber = lot.LotNumber;
            existingLot.EntryDate = lot.EntryDate;
            existingLot.Status = lot.Status;
            existingLot.UpdateAt = DateTime.UtcNow;
            existingLot.UpdatedBy = 1;

            existingDetail.ProductId = lot.ProductId;
            existingDetail.Quantity = lotDetail.Quantity;
            existingDetail.Unit_Price = lotDetail.Unit_Price;
            existingDetail.Parchase_Price = lotDetail.Parchase_Price;
            existingDetail.Current_Stock = lotDetail.Quantity;
            existingDetail.UpdateAt = DateTime.UtcNow;
            existingDetail.UpdatedBy = 1;

            if (quantityDifference != 0)
            {
                await AdjustStockInternalAsync(lot.ProductId, quantityDifference);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(existingLot.Id) ?? existingLot;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var lot = await _db.Lots.FindAsync(id);
            if (lot == null)
            {
                return false;
            }

            var lotDetail = await _db.LotDetails.FirstOrDefaultAsync(ld => ld.LotId == id);
            if (lotDetail != null)
            {
                await AdjustStockInternalAsync(lot.ProductId, -lotDetail.Quantity);
                _db.LotDetails.Remove(lotDetail);
            }

            var approvals = await _db.LotApprovals.Where(la => la.LotId == id).ToListAsync();
            if (approvals.Count > 0)
            {
                _db.LotApprovals.RemoveRange(approvals);
            }

            _db.Lots.Remove(lot);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ApproveAsync(int lotId, int approverId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var lot = await _db.Lots.FindAsync(lotId);
            if (lot == null)
            {
                return false;
            }

            lot.Status = "Active";
            lot.UpdateAt = DateTime.UtcNow;
            lot.UpdatedBy = approverId;

            var approval = new LotApproval
            {
                LotId = lotId,
                ApproverId = approverId,
                EnteredId = lot.CreatedBy ?? approverId,
                ApprovalDate = DateTime.UtcNow,
                Status = "Approved",
                CreateAt = DateTime.UtcNow,
                CreatedBy = approverId
            };

            _db.LotApprovals.Add(approval);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> RejectAsync(int lotId, int approverId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var lot = await _db.Lots.FindAsync(lotId);
            if (lot == null)
            {
                return false;
            }

            lot.Status = "Rejected";
            lot.UpdateAt = DateTime.UtcNow;
            lot.UpdatedBy = approverId;

            var lotDetail = await _db.LotDetails.FirstOrDefaultAsync(ld => ld.LotId == lotId);
            if (lotDetail != null)
            {
                await AdjustStockInternalAsync(lot.ProductId, -lotDetail.Quantity);
            }

            var approval = new LotApproval
            {
                LotId = lotId,
                ApproverId = approverId,
                EnteredId = lot.CreatedBy ?? approverId,
                ApprovalDate = DateTime.UtcNow,
                Status = "Rejected",
                CreateAt = DateTime.UtcNow,
                CreatedBy = approverId
            };

            _db.LotApprovals.Add(approval);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Shared internal helper to adjust stock within an active database transaction
    private async Task AdjustStockInternalAsync(int productId, int quantityChange)
    {
        var stock = await _db.Stocks.FirstOrDefaultAsync(s => s.ProductId == productId);
        if (stock != null)
        {
            stock.Quantity = Math.Max(0, stock.Quantity + quantityChange);
            stock.UpdateAt = DateTime.UtcNow;
        }
        else
        {
            _db.Stocks.Add(new Stock
            {
                ProductId = productId,
                Quantity = Math.Max(0, quantityChange),
                CreateAt = DateTime.UtcNow,
                UpdateAt = DateTime.UtcNow,
                CreatedBy = 1
            });
        }
    }
}
