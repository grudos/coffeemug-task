using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Customers.Dtos;

public record CustomerDto(int Id, string Name, CustomerLocation Location)
{
    public static CustomerDto From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Location);
}
