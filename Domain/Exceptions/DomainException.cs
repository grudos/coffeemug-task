namespace InventoryManagement.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class InsufficientStockException : DomainException
{
    public int ProductId { get; }
    public string ProductName { get; }
    public int AvailableStock { get; }
    public int RequestedQuantity { get; }

    public InsufficientStockException(int productId, string productName, int requestedQuantity, int availableStock)
        : base($"Insufficient stock for product '{productName}' (ID: {productId}). " +
               $"Available: {availableStock}, Requested: {requestedQuantity}.")
    {
        ProductId = productId;
        ProductName = productName;
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.") { }
}
