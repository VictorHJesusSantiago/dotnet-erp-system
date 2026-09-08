using FluentValidation;
using ERP.Application.DTOs.Finance;

namespace ERP.Application.Validators;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.SubType).IsInEnum();
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
    }
}
