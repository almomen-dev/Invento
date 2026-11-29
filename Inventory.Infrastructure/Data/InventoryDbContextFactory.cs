using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Inventory.Infrastructure.Data;

/// <summary>Provides MySQL settings to EF Core migration commands without starting the API.</summary>
public class InventoryDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
{
    public InventoryDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Port=3306;Database=inventorydb;User=root;Password=;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseMySql(connectionString, serverVersion)
            .Options;

        return new InventoryDbContext(options);
    }
}
