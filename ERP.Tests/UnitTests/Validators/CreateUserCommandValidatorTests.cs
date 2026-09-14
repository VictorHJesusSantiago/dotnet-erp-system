using ERP.Application.DTOs.UserManagement;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator;
    public CreateUserCommandValidatorTests() => _validator = new CreateUserCommandValidator();
    [Fact]
    public void Should_Have_Error_When_Password_Is_Weak()
    {
        var command = new CreateUserCommand { Password = "weak" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }
    [Fact]
    public void Should_Have_Error_When_RoleIds_Is_Empty()
    {
        var command = new CreateUserCommand { RoleIds = new List<Guid>() };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.RoleIds);
    }
}
