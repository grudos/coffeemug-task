using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace InventoryManagement.IntegrationTests.Infrastructure;

/// <summary>
/// Custom WebApplicationFactory that swaps SQLite for an in-memory EF Core database.
/// </summary>
public class InventoryWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"inventory-tests-{Guid.NewGuid():N}.db";

    /// Configure a fixed date before creating the client.
    public DateTime UtcNow { get; set; } = new DateTime(2026, 6, 7, 12, 0, 0, DateTimeKind.Utc);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext registration
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();

            // Add in-memory database (separate per factory instance - test isolation)
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={_dbName}"));

            // Replace IDateProvider with a controllable mock
            var dtDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IDateProvider));
            if (dtDescriptor is not null)
                services.Remove(dtDescriptor);

            var dateProviderMock = new Mock<IDateProvider>();
            dateProviderMock.Setup(d => d.Today).Returns(() => DateOnly.FromDateTime(UtcNow));
            services.AddScoped<IDateProvider>(_ => dateProviderMock.Object);
        });

        builder.UseEnvironment("Test");
    }

    /// <summary>
    /// Creates the database schema and returns a ready-to-use HTTP client.
    /// </summary>
    public HttpClient CreateClientWithDb()
    {
        var client = CreateClient();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        return client;
    }
}
