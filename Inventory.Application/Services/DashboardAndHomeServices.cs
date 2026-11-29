using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Application.Mapping;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.Services;

/// <summary>
/// Builds analytics and summary data for the Admin Dashboard.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISubCategoryRepository _subCategoryRepository;
    private readonly IStockRepository _stockRepository;

    public DashboardService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ISubCategoryRepository subCategoryRepository,
        IStockRepository stockRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _subCategoryRepository = subCategoryRepository;
        _stockRepository = stockRepository;
    }

    public async Task<DashboardDto> GetDashboardSummaryAsync()
    {
        // Note: EF Core DbContext is not thread-safe for concurrent queries on one scoped instance,
        // so we await each repository call sequentially.
        var totalProducts = await _productRepository.CountAsync();
        var totalCategories = await _categoryRepository.CountAsync();
        var totalSubCategories = await _subCategoryRepository.CountAsync();
        var totalStock = await _stockRepository.GetTotalQuantityAsync();

        var recentProducts = await _productRepository.GetRecentAsync(5);
        var categories = await _categoryRepository.GetAllAsync();
        var lowStockItems = await _stockRepository.GetLowStockAsync(5);
        var allStocks = await _stockRepository.GetAllAsync();

        var stockByProductId = allStocks
            .GroupBy(s => s.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.Quantity));

        var categoryNames = new List<string>();
        var categoryProductCounts = new List<int>();
        var categoryStockCounts = new List<int>();

        foreach (var category in categories)
        {
            categoryNames.Add(category.CategoryName ?? "Unnamed");
            categoryProductCounts.Add(await _productRepository.CountByCategoryIdAsync(category.Id));
            categoryStockCounts.Add(await _stockRepository.GetTotalQuantityByCategoryIdAsync(category.Id));
        }

        return new DashboardDto
        {
            TotalProducts = totalProducts,
            TotalCategories = totalCategories,
            TotalSubCategories = totalSubCategories,
            TotalStock = totalStock,
            RecentProducts = recentProducts
                .Select(p => DtoMapper.ToProductDto(p, stockByProductId.GetValueOrDefault(p.Id, 0)))
                .ToList(),
            CategoryNames = categoryNames,
            CategoryProductCounts = categoryProductCounts,
            CategoryStockCounts = categoryStockCounts,
            LowStockProducts = lowStockItems.Select(DtoMapper.ToStockDto).ToList()
        };
    }
}

/// <summary>
/// Builds data for the main Home showcase page.
/// </summary>
public class HomeService : IHomeService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IStockRepository _stockRepository;

    public HomeService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IStockRepository stockRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _stockRepository = stockRepository;
    }

    public async Task<HomeDto> GetHomePageDataAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var categories = await _categoryRepository.GetAllAsync();
        var stocks = await _stockRepository.GetAllAsync();

        var stockByProductId = stocks
            .GroupBy(s => s.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.Quantity));

        return new HomeDto
        {
            Products = products
                .OrderByDescending(p => p.Id)
                .Select(p => DtoMapper.ToProductDto(p, stockByProductId.GetValueOrDefault(p.Id, 0)))
                .ToList(),
            Categories = categories.Select(DtoMapper.ToCategoryDto).ToList(),
            TotalStockUnits = stocks.Sum(s => s.Quantity)
        };
    }
}

/// <summary>
/// Provides employee/customer directory and featured profile data.
/// </summary>
public class EmployeeProfileService : IEmployeeProfileService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeProfileService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeProfileDto>> GetAllEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();

        return employees.Select(e => new EmployeeProfileDto
        {
            Id = e.Id,
            FullName = e.FullName,
            Gender = e.Gender,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            Address = e.Address,
            DepartmentName = e.Department?.Name ?? "Operations",
            IsActive = e.IsActive
        }).ToList();
    }

    public async Task<EmployeeProfileDto> GetFeaturedProfileAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        var first = employees.FirstOrDefault();

        if (first != null)
        {
            return new EmployeeProfileDto
            {
                Id = first.Id,
                FullName = first.FullName,
                Gender = first.Gender,
                Email = first.Email,
                PhoneNumber = first.PhoneNumber,
                Address = first.Address,
                DepartmentName = first.Department?.Name ?? "Administration",
                IsActive = first.IsActive
            };
        }

        // Fallback default profile when the Employees table has no seeded rows yet
        return new EmployeeProfileDto
        {
            Id = 1,
            FullName = "Al Momen",
            Gender = "Male",
            Email = "almomen.dev@gmail.com",
            PhoneNumber = "820-885-3321",
            Address = "Dhaka, Bangladesh",
            DepartmentName = "Administration",
            IsActive = true
        };
    }
}
