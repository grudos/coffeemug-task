using FluentAssertions;
using InventoryManagement.Application.Orders.Services;

namespace InventoryManagement.UnitTests.Orders;

public class PolishHolidayProviderTests
{
    private readonly PolishHolidayProvider _sut = new();

    [Theory]
    [InlineData(2026, 1, 1)]
    [InlineData(2026, 1, 6)]
    [InlineData(2026, 4, 5)] // Easter Sunday
    [InlineData(2026, 4, 6)] // Easter Monday
    [InlineData(2026, 5, 1)]
    [InlineData(2026, 5, 3)]
    [InlineData(2026, 5, 24)] // Pentecost
    [InlineData(2026, 6, 4)] // Corpus Christi
    [InlineData(2026, 8, 15)]
    [InlineData(2026, 11, 1)]
    [InlineData(2026, 11, 11)]
    [InlineData(2026, 12, 24)]
    [InlineData(2026, 12, 25)]
    [InlineData(2026, 12, 26)]
    public void IsPolishHoliday_ReturnsTrue_ForKnownHolidays(int year, int month, int day)
    {
        var date = new DateOnly(year, month, day);
        _sut.IsHoliday(date).Should().BeTrue(
            because: $"{date:yyyy-MM-dd} is a Polish bank holiday");
    }

    [Theory]
    [InlineData(2026, 10, 31)]
    [InlineData(2026, 3, 15)]
    [InlineData(2026, 6, 3)]
    public void IsPolishHoliday_ReturnsFalse_ForNonHolidays(int year, int month, int day)
    {
        var date = new DateOnly(year, month, day);
        _sut.IsHoliday(date).Should().BeFalse(
            because: $"{date:yyyy-MM-dd} is NOT a Polish bank holiday");
    }

    [Fact]
    public void BlackFriday_IsLastFridayOfNovember()
    {
        _sut.IsBlackFriday(new DateOnly(2026, 11, 27)).Should().BeTrue();
        _sut.IsBlackFriday(new DateOnly(2026, 11, 22)).Should().BeFalse();
        _sut.IsBlackFriday(new DateOnly(2026, 11, 28)).Should().BeFalse();

        _sut.IsBlackFriday(new DateOnly(2025, 11, 28)).Should().BeTrue();
        _sut.IsBlackFriday(new DateOnly(2025, 11, 21)).Should().BeFalse();
    }
}
