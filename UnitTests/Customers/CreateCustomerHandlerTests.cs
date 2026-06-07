using FluentAssertions;
using InventoryManagement.Application.Customers.Commands.CreateCustomer;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Interfaces;
using Moq;

namespace InventoryManagement.UnitTests.Customers;

public class CreateCustomerHandlerTests
{
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();

    private CreateCustomerCommandHandler CreateSut() =>
        new(_customerRepoMock.Object);

    [Fact]
    public async Task Handle_ValidCommand_CreatesAndReturnsCustomer()
    {
        _customerRepoMock.Setup(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _customerRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CreateCustomerCommand
        {
            Name = "Logan Sargeant",
            Location = CustomerLocation.US
        };

        var sut = CreateSut();
        var result = await sut.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Logan Sargeant");
        result.Location.Should().Be(CustomerLocation.US);

        _customerRepoMock.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
        _customerRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
