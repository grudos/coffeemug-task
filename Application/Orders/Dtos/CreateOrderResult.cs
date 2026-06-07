namespace InventoryManagement.Application.Orders.Dtos;

public record CreateOrderResult(
    int OrderId,
    decimal TotalValue,
    decimal DiscountPercent,
    string DiscountReason);
