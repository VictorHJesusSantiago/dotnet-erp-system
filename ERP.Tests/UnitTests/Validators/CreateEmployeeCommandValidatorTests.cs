using ERP.Application.DTOs.HR;
using ERP.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace ERP.Tests.UnitTests.Validators;

public class CreateEmployeeCommandValidatorTests
{
    private readonly CreateEmployeeCommandValidator _validator;
    public CreateEmployeeCommandValidatorTests() => _validator = new CreateEmployeeCommandValidator();
    [Fact]
    public void Should_Have_Error_When_EmployeeCode_Is_Empty()
    {
        var command = new CreateEmployeeCommand { EmployeeCode = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.EmployeeCode);
    }
    [Fact]
    public void Should_Have_Error_When_FirstName_Is_Empty()
    {
        var command = new CreateEmployeeCommand { FirstName = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }
    [Fact]
    public void Should_Have_Error_When_Email_Is_Invalid()
    {
        var command = new CreateEmployeeCommand { Email = "invalid-email" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
    [Fact]
    public void Should_Not_Have_Error_When_Command_Is_Valid()
    {
        var command = new CreateEmployeeCommand
        {
            EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe",
            Email = "john@email.com", PhoneNumber = "1234567890",
            DateOfBirth = new DateTime(1990, 1, 1), HireDate = DateTime.Today,
            Gender = "Male", DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid()
        };
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
