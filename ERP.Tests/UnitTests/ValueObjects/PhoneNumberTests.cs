using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Tests.UnitTests.ValueObjects;

public class PhoneNumberTests
{
    [Fact]
    public void Should_Create_PhoneNumber()
    {
        var phone = new PhoneNumber("+1", "5551234567");
        phone.CountryCode.Should().Be("+1");
        phone.Number.Should().Be("5551234567");
    }

    [Fact]
    public void Should_Get_Full_Number()
    {
        var phone = new PhoneNumber("+1", "5551234567");
        phone.GetFullNumber().Should().Be("+15551234567");
    }

    [Fact]
    public void Should_Format_PhoneNumber()
    {
        var phone = new PhoneNumber("+1", "5551234567");
        var formatted = phone.Format();
        formatted.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Should_Be_Equal_When_Same_Values()
    {
        var phone1 = new PhoneNumber("+1", "5551234567");
        var phone2 = new PhoneNumber("+1", "5551234567");
        phone1.Equals(phone2).Should().BeTrue();
        phone1.GetHashCode().Should().Be(phone2.GetHashCode());
    }

    [Fact]
    public void Should_Not_Be_Equal_When_Different()
    {
        var phone1 = new PhoneNumber("+1", "5551234567");
        var phone2 = new PhoneNumber("+1", "5559876543");
        phone1.Equals(phone2).Should().BeFalse();
    }
}
