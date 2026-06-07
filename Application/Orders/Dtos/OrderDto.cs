using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Orders.Dtos;

public record OrderDto(
    int Id,
    int CustomerId,
    IReadOnlyCollection<OrderItemDto> Items,
    decimal TotalValue,
    decimal DiscountPercent,
    string DiscountReason,
    DateTime CreatedAt)
{
    public static OrderDto From(Order order) =>
        new(
            order.Id,
            order.CustomerId,
            order.Items.Select(OrderItemDto.From).ToList(),
            order.TotalValue,
            order.DiscountPercent,
            order.DiscountReason,
            order.CreatedAt);
}
