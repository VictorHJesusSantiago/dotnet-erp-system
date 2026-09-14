using ERP.Application.DTOs.CRM;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateLeadCommandValidatorTests
{
    private readonly CreateLeadCommandValidator _validator;
    public CreateLeadCommandValidatorTests() => _validator = new CreateLeadCommandValidator();
    [Fact]
    public void Should_Have_Error_When_FirstName_Is_Empty()
    {
        var command = new CreateLeadCommand { FirstName = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }
    [Fact]
    public void Should_Have_Error_When_Email_Is_Invalid()
    {
        var command = new CreateLeadCommand { Email = "not-an-email" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
