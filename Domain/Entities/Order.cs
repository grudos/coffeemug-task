namespace InventoryManagement.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalValue { get; private set; }
    public decimal DiscountPercent { get; private set; }
    public string DiscountReason { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public Customer? Customer { get; private set; }

    private readonly List<OrderItem> _items = new();

    private Order() { }

    public static Order Create(
        int customerId,
        List<OrderItem> items,
        decimal totalValue,
        decimal discountPercent,
        string discountReason)
    {
        var order = new Order
        {
            CreatedAt = DateTime.UtcNow
        };
        order.Update(customerId, items, totalValue, discountPercent, discountReason);
        return order;
    }

    public void Update(
        int customerId,
        List<OrderItem> items,
        decimal totalValue,
        decimal discountPercent,
        string discountReason)
    {
        if (customerId <= 0)
            throw new ArgumentException("CustomerId must be greater than zero.", nameof(customerId));
        if (items is null || items.Count == 0)
            throw new ArgumentException("Order must contain at least one item.", nameof(items));
        if (totalValue < 0)
            throw new ArgumentException("TotalValue cannot be negative.", nameof(totalValue));
        if (discountPercent is < 0 or > 100)
            throw new ArgumentException("DiscountPercent must be between 0 and 100.", nameof(discountPercent));
        if (discountReason is null)
            throw new ArgumentException("DiscountReason is required.", nameof(discountReason));

        CustomerId = customerId;
        _items.Clear();
        _items.AddRange(items);
        TotalValue = totalValue;
        DiscountPercent = discountPercent;
        DiscountReason = discountReason;
    }
}
