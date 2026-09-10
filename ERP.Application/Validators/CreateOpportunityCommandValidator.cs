using FluentValidation;
using ERP.Application.DTOs.CRM;

namespace ERP.Application.Validators;

public class CreateOpportunityCommandValidator : AbstractValidator<CreateOpportunityCommand>
{
    public CreateOpportunityCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ExpectedCloseDate).GreaterThan(DateTime.Today);
        RuleFor(x => x.Probability).InclusiveBetween(0, 100).When(x => x.Probability.HasValue);
    }
}
