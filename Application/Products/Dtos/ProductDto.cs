using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Products.Dtos;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock)
{
    public static ProductDto From(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price, product.Stock);
}
