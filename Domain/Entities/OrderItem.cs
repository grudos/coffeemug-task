namespace InventoryManagement.Domain.Entities;

public class OrderItem
{
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    public Order? Order { get; private set; }
    public Product? Product { get; private set; }

    private OrderItem() { }

    public static OrderItem Create(int productId, string productName, decimal unitPrice, int quantity)
    {
        var item = new OrderItem();
        item.Update(productId, productName, unitPrice, quantity);
        return item;
    }

    public void Update(int productId, string productName, decimal unitPrice, int quantity)
    {
        if (productId <= 0)
            throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("ProductName is required.", nameof(productName));
        if (unitPrice <= 0)
            throw new ArgumentException("UnitPrice must be greater than zero.", nameof(unitPrice));
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
