namespace InventoryManagement.Application.Common.Exceptions;

public class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message) { }
}

public class NotFoundException : ApplicationException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.") { }
}

public class InsufficientStockException : ApplicationException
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

public class ConflictException : ApplicationException
{
    public ConflictException(string message) : base(message) { }
}
