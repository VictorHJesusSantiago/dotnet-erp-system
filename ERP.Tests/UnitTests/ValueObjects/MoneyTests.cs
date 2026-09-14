using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Tests.UnitTests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Should_Create_Money_With_Valid_Values()
    {
        var money = new Money(100m, "USD");
        money.Amount.Should().Be(100m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Should_Add_Money_Same_Currency()
    {
        var money1 = new Money(100m, "USD");
        var money2 = new Money(50m, "USD");
        var result = money1 + money2;
        result.Amount.Should().Be(150m);
    }

    [Fact]
    public void Should_Subtract_Money()
    {
        var money1 = new Money(100m, "USD");
        var money2 = new Money(30m, "USD");
        var result = money1 - money2;
        result.Amount.Should().Be(70m);
    }

    [Fact]
    public void Should_Multiply_Money()
    {
        var money = new Money(100m, "USD");
        var result = money * 3;
        result.Amount.Should().Be(300m);
    }

    [Fact]
    public void Should_Compare_Money()
    {
        var money1 = new Money(100m, "USD");
        var money2 = new Money(200m, "USD");
        var money3 = new Money(100m, "USD");

        (money1 < money2).Should().BeTrue();
        (money2 > money1).Should().BeTrue();
        (money1 == money3).Should().BeTrue();
        (money1 != money2).Should().BeTrue();
    }

    [Fact]
    public void Should_Be_Equal_When_Same_Values()
    {
        var money1 = new Money(100m, "USD");
        var money2 = new Money(100m, "USD");
        money1.Equals(money2).Should().BeTrue();
        money1.GetHashCode().Should().Be(money2.GetHashCode());
    }
}
