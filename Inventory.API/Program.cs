using Inventory.Application.Interfaces;
using Inventory.Application.Services;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Data;
using Inventory.Infrastructure.Logging;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 1. Add Web API Controllers and Swagger/OpenAPI
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // 2. Allow Inventory.Web (or local clients) to call this API
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowWebClient", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        // 3. Configure EF Core DbContext (Infrastructure Layer)
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        var mysqlVersion = new MySqlServerVersion(new Version(8, 0, 36));
        builder.Services.AddDbContext<InventoryDbContext>(options =>
            options.UseMySql(connectionString, mysqlVersion));

        // 4. Register Repositories & Logger (Infrastructure Layer)
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
        builder.Services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
        builder.Services.AddScoped<IStockRepository, StockRepository>();
        builder.Services.AddScoped<ILotRepository, LotRepository>();
        builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddSingleton<IAppLogger, ConsoleLogger>();

        // 5. Register Application Services (Application Layer)
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<ICategoryService, CategoryService>();
        builder.Services.AddScoped<ISubCategoryService, SubCategoryService>();
        builder.Services.AddScoped<IStockService, StockService>();
        builder.Services.AddScoped<ILotService, LotService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddScoped<IHomeService, HomeService>();
        builder.Services.AddScoped<IEmployeeProfileService, EmployeeProfileService>();

        var app = builder.Build();

        // Create the MySQL tables when this is a new installation, then seed starter accounts.
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
                await db.Database.EnsureCreatedAsync();
                await InventoryDbSeeder.SeedAsync(db, app.Configuration);
            }
            catch (Exception exception)
            {
                // Keep the API online so callers receive a clear database error instead of a connection refusal.
                app.Logger.LogError(exception, "Database startup or account seeding failed. Check MySQL and restart Inventory.API.");
            }
        }

        // Configure HTTP pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Inventory.Web calls the local API over HTTP during development.
        // Keep HTTPS redirection enabled for deployed environments.
        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }
        app.UseCors("AllowWebClient");
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
