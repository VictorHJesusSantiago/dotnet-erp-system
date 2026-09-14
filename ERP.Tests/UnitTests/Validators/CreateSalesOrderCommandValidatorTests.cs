using ERP.Application.DTOs.Sales;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateSalesOrderCommandValidatorTests
{
    private readonly CreateSalesOrderCommandValidator _validator;
    public CreateSalesOrderCommandValidatorTests() => _validator = new CreateSalesOrderCommandValidator();
    [Fact]
    public void Should_Have_Error_When_CustomerId_Is_Empty()
    {
        var command = new CreateSalesOrderCommand { CustomerId = Guid.Empty };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.CustomerId);
    }
    [Fact]
    public void Should_Have_Error_When_Items_Is_Empty()
    {
        var command = new CreateSalesOrderCommand { Items = new List<SalesOrderItemDto>() };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Items);
    }
}
