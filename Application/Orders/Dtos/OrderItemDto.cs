using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Orders.Dtos;

public record OrderItemDto(
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal)
{
    public static OrderItemDto From(OrderItem item) =>
        new(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity, item.LineTotal);
}
