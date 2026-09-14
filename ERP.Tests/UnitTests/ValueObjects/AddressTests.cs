using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Tests.UnitTests.ValueObjects;

public class AddressTests
{
    [Fact]
    public void Should_Create_Address_With_Valid_Values()
    {
        var address = new Address("123 Main St", "Suite 100", "New York", "NY", "10001", "US");
        address.Street1.Should().Be("123 Main St");
        address.Street2.Should().Be("Suite 100");
        address.City.Should().Be("New York");
        address.State.Should().Be("NY");
        address.PostalCode.Should().Be("10001");
        address.Country.Should().Be("US");
    }

    [Fact]
    public void Should_Return_Full_Address()
    {
        var address = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        var fullAddress = address.GetFullAddress();
        fullAddress.Should().Contain("123 Main St");
        fullAddress.Should().Contain("New York");
        fullAddress.Should().Contain("NY");
        fullAddress.Should().Contain("10001");
        fullAddress.Should().Contain("US");
    }

    [Fact]
    public void Should_Be_Equal_When_Same_Values()
    {
        var address1 = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        var address2 = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        address1.Equals(address2).Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Be_Equal_When_Different()
    {
        var address1 = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        var address2 = new Address("456 Oak Ave", null, "Boston", "MA", "02101", "US");
        address1.Equals(address2).Should().BeFalse();
    }

    [Fact]
    public void Should_Get_HashCode()
    {
        var address1 = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        var address2 = new Address("123 Main St", null, "New York", "NY", "10001", "US");
        address1.GetHashCode().Should().Be(address2.GetHashCode());
    }

    [Fact]
    public void Should_Validate_Country_Code()
    {
        var address = new Address("123 Main St", null, "New York", "NY", "10001", "USA");
        address.IsValid().Should().BeFalse();
    }
}
