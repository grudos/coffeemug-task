using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Application.Orders.Commands.CreateOrder;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Interfaces;

namespace InventoryManagement.Application.Orders.Commands;

internal static class OrderPreparation
{
    public static async Task<List<OrderItem>> BuildItemsAndDeductStockAsync(
        IProductRepository productRepository,
        Customer customer,
        IEnumerable<OrderItemRequest> requestedItems,
        CancellationToken cancellationToken)
    {
        var groupedItems = requestedItems
            .GroupBy(i => i.ProductId)
            .Select(g => new OrderItemRequest(g.Key, g.Sum(i => i.Quantity)))
            .ToList();

        var productIds = groupedItems.Select(p => p.ProductId);
        var products = (await productRepository.GetByIdsAsync(productIds, cancellationToken)).ToList();
        var orderItems = new List<OrderItem>();

        foreach (var requested in groupedItems)
        {
            var product = products.FirstOrDefault(p => p.Id == requested.ProductId)
                ?? throw new NotFoundException(nameof(Product), requested.ProductId);

            if (product.Stock < requested.Quantity)
                throw new InsufficientStockException(product.Id, product.Name, requested.Quantity, product.Stock);

            product.DecreaseStock(requested.Quantity);

            orderItems.Add(OrderItem.Create(
                product.Id,
                product.Name,
                product.Price * GetLocationModifier(customer.Location),
                requested.Quantity));
        }

        return orderItems;
    }

    public static async Task RestoreStockAsync(
        IProductRepository productRepository,
        IEnumerable<OrderItem> items,
        CancellationToken cancellationToken)
    {
        var itemList = items.ToList();
        var products = (await productRepository.GetByIdsAsync(itemList.Select(i => i.ProductId), cancellationToken)).ToList();

        foreach (var item in itemList)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            product.IncreaseStock(item.Quantity);
        }
    }

    private static decimal GetLocationModifier(CustomerLocation location) =>
        location switch
        {
            CustomerLocation.Europe => 1.15m,
            CustomerLocation.Asia => 1.05m,
            _ => 1.00m
        };
}
