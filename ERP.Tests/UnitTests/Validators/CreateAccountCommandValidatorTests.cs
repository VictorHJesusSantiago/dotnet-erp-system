using ERP.Application.DTOs.Finance;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateAccountCommandValidatorTests
{
    private readonly CreateAccountCommandValidator _validator;
    public CreateAccountCommandValidatorTests() => _validator = new CreateAccountCommandValidator();
    [Fact]
    public void Should_Have_Error_When_Code_Is_Empty()
    {
        var command = new CreateAccountCommand { Code = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Code);
    }
    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var command = new CreateAccountCommand { Name = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
