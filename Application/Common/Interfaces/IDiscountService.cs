using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Common.Interfaces;

public record DiscountResult(
    decimal DiscountPercent,
    decimal DiscountAmount,
    decimal TotalValue,
    string Reason);

public interface IDiscountService
{
    DiscountResult Calculate(Customer customer, IReadOnlyCollection<OrderItem> items);
}
