using FluentAssertions;
using InventoryManagement.Application.Products.Commands.CreateProduct;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Interfaces;
using Moq;

namespace InventoryManagement.UnitTests.Products;

public class CreateProductHandlerTests
{
    private readonly Mock<IProductRepository> _productRepoMock = new();

    private CreateProductCommandHandler CreateSut() =>
        new(_productRepoMock.Object);

    [Fact]
    public async Task Handle_ValidCommand_CreatesAndReturnsProductId()
    {
        _productRepoMock.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _productRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CreateProductCommand
        {
            Name = "Laptop",
            Description = "14-inch Laptop",
            Price = 1500m,
            Stock = 20
        };

        var sut = CreateSut();
        var result = await sut.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Laptop");
        result.Price.Should().Be(1500m);

        _productRepoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _productRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidCommand_PersistsToRepository()
    {
        Product? capturedProduct = null;
        _productRepoMock.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((p, _) => capturedProduct = p)
            .Returns(Task.CompletedTask);
        _productRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CreateProductCommand
        {
            Name = "Keyboard",
            Description = "Mechanical Keyboard",
            Price = 150m,
            Stock = 50
        };

        var sut = CreateSut();
        await sut.Handle(command, CancellationToken.None);

        capturedProduct.Should().NotBeNull();
        capturedProduct!.Name.Should().Be("Keyboard");
        capturedProduct.Stock.Should().Be(50);
    }
}
