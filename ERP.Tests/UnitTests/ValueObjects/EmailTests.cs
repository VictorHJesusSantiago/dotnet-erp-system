using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Tests.UnitTests.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Should_Create_Email()
    {
        var email = new Email("test@example.com");
        email.Value.Should().Be("test@example.com");
    }

    [Fact]
    public void Should_Validate_Correct_Email()
    {
        var email = new Email("test@example.com");
        email.IsValid().Should().BeTrue();
    }

    [Fact]
    public void Should_Invalidate_Wrong_Email()
    {
        var email = new Email("not-an-email");
        email.IsValid().Should().BeFalse();
    }

    [Fact]
    public void Should_Get_Local_Part()
    {
        var email = new Email("test@example.com");
        email.GetLocalPart().Should().Be("test");
    }

    [Fact]
    public void Should_Get_Domain()
    {
        var email = new Email("test@example.com");
        email.GetDomain().Should().Be("example.com");
    }

    [Fact]
    public void Should_Be_Equal_When_Same_Value()
    {
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");
        email1.Equals(email2).Should().BeTrue();
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    [Fact]
    public void Should_Not_Be_Equal_When_Different()
    {
        var email1 = new Email("test@example.com");
        var email2 = new Email("other@example.com");
        email1.Equals(email2).Should().BeFalse();
    }

    [Fact]
    public void Should_Be_Case_Insensitive()
    {
        var email1 = new Email("TEST@EXAMPLE.COM");
        var email2 = new Email("test@example.com");
        email1.Equals(email2).Should().BeTrue();
    }
}
