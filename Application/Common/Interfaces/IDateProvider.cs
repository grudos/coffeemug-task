namespace InventoryManagement.Application.Common.Interfaces;

public interface IDateProvider
{
    DateOnly Today { get; }
}
