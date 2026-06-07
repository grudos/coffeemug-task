using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class Customer
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public CustomerLocation Location { get; private set; }

    private Customer() { }

    public static Customer Create(string name, CustomerLocation location)
    {
        var customer = new Customer();
        customer.Update(name, location);
        return customer;
    }

    public void Update(string name, CustomerLocation location)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        Name = name;
        Location = location;
    }
}
