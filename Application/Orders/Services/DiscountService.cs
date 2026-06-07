using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Orders.Services;

public class DiscountService : IDiscountService
{
    private readonly IDateProvider _dateProvider;
    private readonly PolishHolidayProvider _holidayProvider;

    public DiscountService(IDateProvider dateProvider, PolishHolidayProvider? holidayProvider = null)
    {
        _dateProvider = dateProvider;
        _holidayProvider = holidayProvider ?? new PolishHolidayProvider();
    }

    public DiscountResult Calculate(Customer customer, IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count == 0)
            return new DiscountResult(0m, 0m, 0m, "No discount");

        var subtotal = items.Sum(i => i.LineTotal);
        var date = _dateProvider.Today;
        var candidates = new List<DiscountCandidate>
        {
            new(0m, 0m, "No discount")
        };

        var totalQuantity = items.Sum(i => i.Quantity);
        if (totalQuantity >= 50)
            candidates.Add(PercentageDiscount(30m, subtotal, "Volume discount (50+ units)"));
        else if (totalQuantity >= 10)
            candidates.Add(PercentageDiscount(20m, subtotal, "Volume discount (10+ units)"));
        else if (totalQuantity >= 5)
            candidates.Add(PercentageDiscount(10m, subtotal, "Volume discount (5+ units)"));

        if (_holidayProvider.IsBlackFriday(date))
            candidates.Add(PercentageDiscount(25m, subtotal, "Black Friday Sale"));

        if (_holidayProvider.IsHoliday(date))
        {
            var mostExpensiveUnit = items.Max(i => i.UnitPrice);
            var discountAmount = Math.Round(mostExpensiveUnit * 0.15m, 2);
            var effectivePercent = subtotal == 0m
                ? 0m
                : Math.Round(discountAmount / subtotal * 100m, 2);

            candidates.Add(new DiscountCandidate(
                effectivePercent,
                discountAmount,
                "Holiday Sale (15% on most expensive product)"));
        }

        var best = candidates
            .OrderByDescending(c => c.DiscountAmount)
            .ThenByDescending(c => c.DiscountPercent)
            .First();

        return new DiscountResult(
            best.DiscountPercent,
            best.DiscountAmount,
            Math.Round(subtotal - best.DiscountAmount, 2),
            best.Reason);
    }

    private static DiscountCandidate PercentageDiscount(decimal percent, decimal subtotal, string reason)
        => new(percent, Math.Round(subtotal * percent / 100m, 2), reason);

    private sealed record DiscountCandidate(
        decimal DiscountPercent,
        decimal DiscountAmount,
        string Reason);
}
