using InventoryManagement.Application.Common.Interfaces;

namespace InventoryManagement.Infrastructure.Services;

/// <summary>
/// Returns today's date from the system clock.
/// </summary>
public class SystemDateProvider : IDateProvider
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
}