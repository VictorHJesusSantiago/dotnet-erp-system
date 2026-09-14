using FluentAssertions;
using ERP.Application.Validators.Features.Sales;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class SalesValidationTests
{
    [Fact]
    public async Task Should_Pass_Valid_Customer()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "Acme Corp", "acme@example.com", "1234567890",
            null, "Manufacturing", null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_Customer_Without_Code()
    {
        var command = new CreateCustomerCommand(
            "", "Acme Corp", null, null, null, null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "CustomerCode");
    }

    [Fact]
    public async Task Should_Fail_Customer_Without_Name()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "", null, null, null, null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Should_Pass_Customer_With_Valid_Website()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "Acme Corp", null, null, "https://acme.com",
            null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_Customer_With_Invalid_Website()
    {
        var command = new CreateCustomerCommand(
            "CUST001", "Acme Corp", null, null, "not-a-url",
            null, null, null, null, null);

        var validator = new CreateCustomerCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Website");
    }
}
