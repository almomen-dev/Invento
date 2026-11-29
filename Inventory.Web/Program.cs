using Inventory.Application.Interfaces;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.HttpClients;
using Inventory.Infrastructure.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Inventory.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 1. MVC Controllers and Razor Views
        builder.Services.AddControllersWithViews();

        // 2. Cookie Authentication
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/Login";
            });

        // 3. Logging (Infrastructure Layer)
        builder.Services.AddSingleton<IAppLogger, ConsoleLogger>();

        // Home can load before the API finishes creating its MySQL schema.
        builder.Services.AddTransient<ApiStartupRetryHandler>();

        // 4. Register Typed HttpClient Services that communicate with Inventory.API
        var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5150/";

        void ConfigureApiClient(HttpClient client)
        {
            client.BaseAddress = new Uri(apiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        }

        builder.Services.AddHttpClient<IProductService, ProductApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<ICategoryService, CategoryApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<ISubCategoryService, SubCategoryApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<IStockService, StockApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<ILotService, LotApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<IDashboardService, DashboardApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<IHomeService, HomeApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient<IEmployeeProfileService, EmployeeApiClient>(ConfigureApiClient)
            .AddHttpMessageHandler<ApiStartupRetryHandler>();
        builder.Services.AddHttpClient("InventoryApi", ConfigureApiClient);

        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Account}/{action=Login}/{id?}");

        app.Run();
    }
}
