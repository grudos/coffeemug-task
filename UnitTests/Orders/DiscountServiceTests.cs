using FluentAssertions;
using InventoryManagement.Application.Common.Interfaces;
using InventoryManagement.Application.Orders.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Moq;

namespace InventoryManagement.UnitTests.Orders;

public class DiscountServiceTests
{
    private readonly Mock<IDateProvider> _dateProviderMock = new();

    private DiscountService CreateSut(DateOnly date)
    {
        _dateProviderMock.Setup(d => d.Today).Returns(date);
        return new DiscountService(_dateProviderMock.Object);
    }

    private static Customer CreateCustomer(CustomerLocation location = CustomerLocation.US) =>
        Customer.Create("Test", location);

    private static List<OrderItem> Items(params (decimal UnitPrice, int Quantity)[] items) =>
        items.Select(i => OrderItem.Create(1, "TestProduct", i.UnitPrice, i.Quantity)).ToList();

    [Theory]
    [InlineData(4, 0, 400)]
    [InlineData(5, 10, 450)]
    [InlineData(10, 20, 800)]
    [InlineData(50, 30, 3500)]
    public void VolumeDiscount_AppliesCorrectPercentage(int quantity, decimal expectedPercent, decimal expectedTotal)
    {
        var sut = CreateSut(new DateOnly(2026, 3, 15));

        var result = sut.Calculate(CreateCustomer(), Items((100m, quantity)));

        result.DiscountPercent.Should().Be(expectedPercent);
        result.TotalValue.Should().Be(expectedTotal);
    }

    [Fact]
    public void BlackFriday_Applies25PercentDiscount()
    {
        var sut = CreateSut(new DateOnly(2026, 11, 27));

        var result = sut.Calculate(CreateCustomer(), Items((100m, 1)));

        result.DiscountPercent.Should().Be(25);
        result.DiscountAmount.Should().Be(25);
        result.TotalValue.Should().Be(75);
    }

    [Fact]
    public void BlackFriday_DoesNotApplyOnOtherNovemberFriday()
    {
        var sut = CreateSut(new DateOnly(2026, 11, 20));

        var result = sut.Calculate(CreateCustomer(), Items((100m, 1)));

        result.DiscountPercent.Should().Be(0);
        result.TotalValue.Should().Be(100);
    }

    [Fact]
    public void HolidaySale_Applies15PercentToMostExpensiveProductOnly()
    {
        var sut = CreateSut(new DateOnly(2026, 12, 25));

        var result = sut.Calculate(CreateCustomer(), Items((100m, 1), (300m, 2)));

        result.DiscountAmount.Should().Be(45);
        result.TotalValue.Should().Be(655);
        result.Reason.Should().Contain("Holiday Sale");
    }

    [Fact]
    public void HighestDiscountWins_ByCustomerSaving()
    {
        var sut = CreateSut(new DateOnly(2026, 12, 25));

        var result = sut.Calculate(CreateCustomer(), Items((100m, 50), (1000m, 1)));

        result.DiscountPercent.Should().Be(30);
        result.DiscountAmount.Should().Be(1800);
        result.Reason.Should().Contain("Volume");
    }

    [Fact]
    public void BlackFridayWinsOverTenUnitVolumeDiscount()
    {
        var sut = CreateSut(new DateOnly(2026, 11, 27));

        var result = sut.Calculate(CreateCustomer(), Items((100m, 10)));

        result.DiscountPercent.Should().Be(25);
        result.TotalValue.Should().Be(750);
    }
}
