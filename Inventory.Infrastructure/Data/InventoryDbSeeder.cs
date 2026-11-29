using Inventory.Domain.Entities;
using Inventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Inventory.Infrastructure.Data;

/// <summary>Creates the starter roles and accounts once, without resetting existing passwords.</summary>
public static class InventoryDbSeeder
{
    public static async Task SeedAsync(InventoryDbContext db, IConfiguration configuration)
    {
        await SeedCategoriesAsync(db);

        var adminPassword = configuration["SeedAccounts:AdminPassword"];
        var employeePassword = configuration["SeedAccounts:EmployeePassword"];
        if (string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(employeePassword))
        {
            return;
        }

        var adminRole = await GetOrCreateRoleAsync(db, "System Administrator", "Full access to inventory administration.");
        var employeeRole = await GetOrCreateRoleAsync(db, "Employee", "Standard inventory workspace access.");
        await db.SaveChangesAsync();

        await GetOrCreateUserAsync(db, configuration["SeedAccounts:AdminEmail"] ?? "admin@inventa.local", "System Admin", adminPassword, adminRole.Id);

        var employeeEmail = configuration["SeedAccounts:EmployeeEmail"] ?? "employee@inventa.local";
        var employeeUser = await GetOrCreateUserAsync(db, employeeEmail, "Inventory Employee", employeePassword, employeeRole.Id);

        var employee = await db.Employees.FirstOrDefaultAsync(item => item.UserId == employeeUser.Id);
        if (employee == null)
        {
            var department = await db.Departments.FirstOrDefaultAsync(item => item.Name == "Inventory Operations");
            if (department == null)
            {
                department = new Department { Name = "Inventory Operations", Description = "Inventory and stock operations", IsActive = true };
                db.Departments.Add(department);
            }

            var designation = await db.Designations.FirstOrDefaultAsync(item => item.Title == "Inventory Employee");
            if (designation == null)
            {
                designation = new Designation { Title = "Inventory Employee", Description = "Manages day-to-day inventory tasks", IsActive = true };
                db.Designations.Add(designation);
            }

            await db.SaveChangesAsync();
            employee = new Employee
            {
                FullName = employeeUser.Username,
                PhoneNumber = "0000000000",
                Gender = "Not specified",
                Email = employeeUser.Email,
                DateofBirth = new DateTime(2000, 1, 1),
                Address = "",
                JoinDate = DateTime.UtcNow,
                IsActive = true,
                UserId = employeeUser.Id,
                DepartmentId = department.Id
            };
            db.Employees.Add(employee);
            db.Entry(employee).Property("DesignationId").CurrentValue = designation.Id;
        }

        await db.SaveChangesAsync();
    }

    private static async Task<UserRole> GetOrCreateRoleAsync(InventoryDbContext db, string name, string description)
    {
        var role = await db.UserRoles.FirstOrDefaultAsync(item => item.RoleName == name);
        if (role != null) return role;
        role = new UserRole { RoleName = name, Description = description };
        db.UserRoles.Add(role);
        return role;
    }

    private static async Task SeedCategoriesAsync(InventoryDbContext db)
    {
        var starterCategories = new[]
        {
            new ProductCategory { CategoryName = "Electronics", CategoryDescription = "Computers, monitors, and office technology." },
            new ProductCategory { CategoryName = "Furniture", CategoryDescription = "Furniture and fixtures for the workplace." },
            new ProductCategory { CategoryName = "Books", CategoryDescription = "Reference, training, and office publications." },
            new ProductCategory { CategoryName = "Stationery", CategoryDescription = "Notebooks, pens, paper, and everyday office supplies." },
            new ProductCategory { CategoryName = "IoT & Smart Devices", CategoryDescription = "Connected devices and smart equipment." },
            new ProductCategory { CategoryName = "Maintenance Tools", CategoryDescription = "Tools and supplies for facility maintenance." },
            new ProductCategory { CategoryName = "Office Equipment", CategoryDescription = "Printers, scanners, and shared office equipment." },
            new ProductCategory { CategoryName = "Software & Licenses", CategoryDescription = "Operating systems and productivity software." }
        };

        var existingNames = await db.Categories
            .Select(category => category.CategoryName)
            .ToListAsync();
        var normalizedNames = existingNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!.Trim().Equals("Book", StringComparison.OrdinalIgnoreCase) ? "Books" : name!.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var category in starterCategories)
        {
            if (category.CategoryName != null && normalizedNames.Add(category.CategoryName))
            {
                db.Categories.Add(category);
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task<User> GetOrCreateUserAsync(InventoryDbContext db, string email, string username, string password, int roleId)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(item => item.Email.ToLower() == normalizedEmail);
        if (user != null) return user;
        user = new User
        {
            Username = username,
            Email = normalizedEmail,
            Password = PasswordHash.Create(password),
            IsActive = true,
            RoleId = roleId
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}
