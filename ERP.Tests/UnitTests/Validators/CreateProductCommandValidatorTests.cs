using ERP.Application.DTOs.Inventory;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator;
    public CreateProductCommandValidatorTests() => _validator = new CreateProductCommandValidator();
    [Fact]
    public void Should_Have_Error_When_SKU_Is_Empty()
    {
        var command = new CreateProductCommand { SKU = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.SKU);
    }
    [Fact]
    public void Should_Have_Error_When_SellingPrice_Is_Zero()
    {
        var command = new CreateProductCommand { SellingPrice = 0 };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.SellingPrice);
    }
}
