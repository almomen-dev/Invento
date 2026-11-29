using Inventory.Application.DTOs;
using Inventory.Domain.Entities;

namespace Inventory.Application.Mapping;

/// <summary>
/// Manual mapping helpers that convert Domain Entities into Application DTOs.
/// Keeping mapping in plain C# methods keeps the codebase beginner-friendly and easy to debug.
/// </summary>
internal static class DtoMapper
{
    public static ProductDto ToProductDto(Product product, int currentStock = 0)
    {
        return new ProductDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            ProductCode = product.ProductCode,
            SubCategoryId = product.SubCategoryId,
            SubCategoryName = product.SubCategory?.SubCategoryName ?? "N/A",
            CategoryId = product.SubCategory?.CategoryId ?? 0,
            CategoryName = product.SubCategory?.Category?.CategoryName ?? "Uncategorized",
            CurrentStock = currentStock,
            CreateAt = product.CreateAt,
            UpdateAt = product.UpdateAt,
            CreatedBy = product.CreatedBy
        };
    }

    public static CategoryDto ToCategoryDto(ProductCategory category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            CategoryName = category.CategoryName ?? string.Empty,
            CategoryDescription = category.CategoryDescription,
            CreateAt = category.CreateAt,
            UpdateAt = category.UpdateAt
        };
    }

    public static SubCategoryDto ToSubCategoryDto(SubCategory subCategory)
    {
        return new SubCategoryDto
        {
            Id = subCategory.Id,
            SubCategoryName = subCategory.SubCategoryName,
            CategoryId = subCategory.CategoryId,
            CategoryName = subCategory.Category?.CategoryName ?? "No Category"
        };
    }

    public static StockDto ToStockDto(Stock stock)
    {
        return new StockDto
        {
            Id = stock.Id,
            ProductId = stock.ProductId,
            ProductName = stock.Product?.ProductName ?? "Unknown Product",
            ProductCode = stock.Product?.ProductCode ?? "-",
            CategoryName = stock.Product?.SubCategory?.Category?.CategoryName ?? "Uncategorized",
            SubCategoryName = stock.Product?.SubCategory?.SubCategoryName ?? "-",
            Quantity = stock.Quantity,
            UpdateAt = stock.UpdateAt
        };
    }

    public static LotDto ToLotDto(Lot lot)
    {
        // Each Lot currently tracks a primary LotDetail record
        var detail = lot.LotDetails.FirstOrDefault();

        return new LotDto
        {
            Id = lot.Id,
            ProductId = lot.ProductId,
            ProductName = lot.Product?.ProductName ?? "Unknown Product",
            ProductCode = lot.Product?.ProductCode ?? "-",
            LotNumber = lot.LotNumber,
            EntryDate = lot.EntryDate,
            Status = lot.Status,
            Quantity = detail?.Quantity ?? 0,
            UnitPrice = detail?.Unit_Price ?? 0,
            PurchasePrice = detail?.Parchase_Price ?? 0,
            CurrentStock = detail?.Current_Stock ?? 0
        };
    }

    public static LotApprovalDto ToLotApprovalDto(LotApproval approval)
    {
        return new LotApprovalDto
        {
            Id = approval.Id,
            LotId = approval.LotId,
            ApprovalDate = approval.ApprovalDate,
            ApproverName = approval.Approver?.FullName ?? $"Employee #{approval.ApproverId}",
            EnteredByName = approval.Entered?.FullName ?? $"Employee #{approval.EnteredId}",
            Status = approval.Status
        };
    }
}
