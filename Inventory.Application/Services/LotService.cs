using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Handles business logic for Product Lots, Lot Details, and Approval workflows.
/// </summary>
public class LotService : ILotService
{
    private readonly ILotRepository _lotRepository;
    private readonly IProductRepository _productRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public LotService(
        ILotRepository lotRepository,
        IProductRepository productRepository,
        IEmployeeRepository employeeRepository)
    {
        _lotRepository = lotRepository;
        _productRepository = productRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<List<LotDto>> GetAllLotsAsync()
    {
        var lots = await _lotRepository.GetAllAsync();
        return lots.Select(DtoMapper.ToLotDto).ToList();
    }

    public async Task<LotDto?> GetLotByIdAsync(int id)
    {
        var lot = await _lotRepository.GetByIdAsync(id);
        return lot == null ? null : DtoMapper.ToLotDto(lot);
    }

    public async Task<LotDetailsPageDto?> GetLotDetailsPageAsync(int id)
    {
        var lot = await _lotRepository.GetByIdAsync(id);
        if (lot == null)
        {
            return null;
        }

        var approvals = await _lotRepository.GetApprovalsByLotIdAsync(id);

        return new LotDetailsPageDto
        {
            Lot = DtoMapper.ToLotDto(lot),
            Approvals = approvals.Select(DtoMapper.ToLotApprovalDto).ToList()
        };
    }

    public async Task<LotFormDto?> GetLotForEditAsync(int id)
    {
        var lot = await _lotRepository.GetByIdAsync(id);
        if (lot == null)
        {
            return null;
        }

        var detail = await _lotRepository.GetDetailByLotIdAsync(id);

        return new LotFormDto
        {
            Id = lot.Id,
            ProductId = lot.ProductId,
            LotNumber = lot.LotNumber,
            EntryDate = lot.EntryDate,
            Status = lot.Status,
            Quantity = detail?.Quantity ?? 0,
            UnitPrice = detail?.Unit_Price ?? 0,
            PurchasePrice = detail?.Parchase_Price ?? 0
        };
    }

    public async Task<LotDto> CreateLotAsync(LotFormDto form)
    {
        // Map form DTO to Domain Lot and LotDetail entities
        var lot = new Lot
        {
            ProductId = form.ProductId,
            LotNumber = form.LotNumber,
            EntryDate = form.EntryDate,
            Status = "Pending"
        };

        var detail = new LotDetail
        {
            ProductId = form.ProductId,
            Quantity = form.Quantity,
            Unit_Price = form.UnitPrice,
            Parchase_Price = form.PurchasePrice,
            Current_Stock = form.Quantity
        };

        var created = await _lotRepository.CreateWithDetailAsync(lot, detail);
        return DtoMapper.ToLotDto(created);
    }

    public async Task<LotDto?> UpdateLotAsync(LotFormDto form)
    {
        var lot = new Lot
        {
            Id = form.Id,
            ProductId = form.ProductId,
            LotNumber = form.LotNumber,
            EntryDate = form.EntryDate,
            Status = form.Status
        };

        var detail = new LotDetail
        {
            LotId = form.Id,
            ProductId = form.ProductId,
            Quantity = form.Quantity,
            Unit_Price = form.UnitPrice,
            Parchase_Price = form.PurchasePrice,
            Current_Stock = form.Quantity
        };

        var updated = await _lotRepository.UpdateWithDetailAsync(lot, detail);
        return updated == null ? null : DtoMapper.ToLotDto(updated);
    }

    public async Task<bool> DeleteLotAsync(int id)
    {
        return await _lotRepository.DeleteAsync(id);
    }

    public async Task<bool> ApproveLotAsync(int lotId, int approverId)
    {
        return await _lotRepository.ApproveAsync(lotId, approverId);
    }

    public async Task<bool> RejectLotAsync(int lotId, int approverId)
    {
        return await _lotRepository.RejectAsync(lotId, approverId);
    }

    public async Task<List<DropdownItemDto>> GetProductsDropdownAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products
            .Select(p => new DropdownItemDto
            {
                Id = p.Id,
                Name = p.ProductName
            })
            .ToList();
    }

    public async Task<List<DropdownItemDto>> GetEmployeesDropdownAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return employees
            .Select(e => new DropdownItemDto
            {
                Id = e.Id,
                Name = e.FullName
            })
            .ToList();
    }
}
