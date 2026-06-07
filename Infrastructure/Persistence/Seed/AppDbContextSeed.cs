using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Infrastructure.Persistence.Seed;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        if (context.Database.IsRelational())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();

        if (!await context.Customers.AnyAsync())
        {
            var customers = new List<Customer>
            {
                Customer.Create("Jeremy Sochan", CustomerLocation.US),
                Customer.Create("Robert Kubica", CustomerLocation.Europe),
                Customer.Create("Ryoyu Kobayashi", CustomerLocation.Asia),
                Customer.Create("Adam Malysz", CustomerLocation.Europe),
            };

            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} customers.", customers.Count);
        }

        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                Product.Create("Mug", "Ceramic mug 350ml", 12.99m, 100),
                Product.Create("Notebook", "A5 notebook", 8.49m, 200),
                Product.Create("Desk Lamp", "LED lamp", 34.99m, 50),
                Product.Create("Mouse Pad", "Gaming mouse pad", 19.99m, 75),
                Product.Create("USB-C Hub", "USB-C hub", 49.99m, 30),
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} products.", products.Count);
        }
    }
}
