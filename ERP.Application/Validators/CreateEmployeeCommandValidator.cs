using FluentValidation;
using ERP.Application.DTOs.HR;

namespace ERP.Application.Validators;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DateOfBirth).NotEmpty().LessThan(DateTime.Today);
        RuleFor(x => x.HireDate).NotEmpty().GreaterThanOrEqualTo(DateTime.Today.AddDays(-30));
        RuleFor(x => x.Gender).NotEmpty().Must(g => new[] { "Male", "Female", "Other" }.Contains(g));
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.PositionId).NotEmpty();
    }
}
