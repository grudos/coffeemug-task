using FluentAssertions;
using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Application.Orders.Commands.CreateOrder;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Interfaces;
using Moq;
using Xunit;

namespace InventoryManagement.UnitTests.Orders;

public class CreateOrderHandlerTests
{
    private static void SetEntityId<T>(T entity, int id) where T : class
    {
        typeof(T).GetProperty("Id")!.SetValue(entity, id);
    }

    private readonly Mock<IProductRepository> _productRepoMock = new();
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<IDiscountService> _discountServiceMock = new();

    private CreateOrderCommandHandler CreateSut() => new(
        _productRepoMock.Object,
        _orderRepoMock.Object,
        _customerRepoMock.Object,
        _discountServiceMock.Object);

    [Fact]
    public async Task Handle_ValidOrder_CreatesOrderAndDeductsStock()
    {
        const int customerId = 1;
        const int productId = 10;

        var customer = Customer.Create("Joe", CustomerLocation.US);
        var product = Product.Create("Product", "Product description", 50m, 10);
        SetEntityId(customer, customerId);
        SetEntityId(product, productId);

        _customerRepoMock.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _productRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { product });
        _discountServiceMock
            .Setup(d => d.Calculate(customer, It.IsAny<IReadOnlyCollection<OrderItem>>()))
            .Returns(new DiscountResult(10m, 50m, 450m, "Volume discount"));
        _orderRepoMock.Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 10)
        });

        var sut = CreateSut();
        var result = await sut.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.TotalValue.Should().Be(450m);
        product.Stock.Should().Be(0);

        _orderRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InsufficientStock_ThrowsInsufficientStockException()
    {
        const int customerId = 1;
        const int productId = 10;
        var product = Product.Create("Gadget", "Gadget description", 100m, 3);
        SetEntityId(product, productId);

        _customerRepoMock.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Customer.Create("John", CustomerLocation.Europe));
        _productRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { product });

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 5)
        });

        var sut = CreateSut();
        Func<Task> act = () => sut.Handle(command, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<InsufficientStockException>(act);
        exception.Message.Should().Contain("Gadget");

        _orderRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_CustomerNotFound_ThrowsNotFoundException()
    {
        const int customerId = 999;

        _customerRepoMock.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(1, 1)
        });

        var sut = CreateSut();
        Func<Task> act = () => sut.Handle(command, CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task Handle_ProductNotFound_ThrowsNotFoundException()
    {
        const int customerId = 1;
        const int productId = 999;

        _customerRepoMock.Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Customer.Create("Yuki", CustomerLocation.Asia));
        _productRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        var command = new CreateOrderCommand(customerId, new List<OrderItemRequest>
        {
            new(productId, 2)
        });

        var sut = CreateSut();
        Func<Task> act = () => sut.Handle(command, CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
