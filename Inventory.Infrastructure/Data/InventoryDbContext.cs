using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Data;

/// <summary>
/// Entity Framework Core database context for the Inventory Management System.
/// Preserves the exact table names and delete-behavior rules of the existing database.
/// </summary>
public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<Stock> Stocks { get; set; }
    public DbSet<ProductCategory> Categories { get; set; }
    public DbSet<SubCategory> SubCategories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Lot> Lots { get; set; }
    public DbSet<LotDetail> LotDetails { get; set; }
    public DbSet<LotApproval> LotApprovals { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Designation> Designations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Avoid ambiguous cascade paths when lots reference the same product or approver.
        modelBuilder.Entity<LotDetail>()
            .HasOne(ld => ld.Product)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<LotApproval>()
            .HasOne(la => la.Approver)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<LotApproval>()
            .HasOne(la => la.Entered)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);
    }
}
