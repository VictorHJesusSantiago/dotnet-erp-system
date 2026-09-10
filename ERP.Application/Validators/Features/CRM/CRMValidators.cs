using FluentValidation;

namespace ERP.Application.Validators.Features.CRM;

public class CreateLeadCommandValidator : AbstractValidator<CreateLeadCommand>
{
    public CreateLeadCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Lead name is required")
            .MaximumLength(200).WithMessage("Lead name must not exceed 200 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address");

        RuleFor(x => x.Phone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Phone must not exceed 20 characters");

        RuleFor(x => x.Source)
            .NotEmpty().WithMessage("Lead source is required");

        RuleFor(x => x.EstimatedValue)
            .GreaterThanOrEqualTo(0).When(x => x.EstimatedValue.HasValue)
            .WithMessage("Estimated value must be non-negative");
    }
}

public class CreateOpportunityCommandValidator : AbstractValidator<CreateOpportunityCommand>
{
    public CreateOpportunityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Opportunity name is required")
            .MaximumLength(200).WithMessage("Opportunity name must not exceed 200 characters");

        RuleFor(x => x.Stage)
            .NotEmpty().WithMessage("Stage is required");

        RuleFor(x => x.ExpectedCloseDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("Expected close date must be in the future");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0).WithMessage("Amount must be non-negative");

        RuleFor(x => x.Probability)
            .InclusiveBetween(0, 100).When(x => x.Probability.HasValue)
            .WithMessage("Probability must be between 0 and 100");
    }
}

public record CreateLeadCommand(
    string Name,
    string? Email,
    string? Phone,
    string? Company,
    string Source,
    string? Industry,
    decimal? EstimatedValue,
    string? Notes
) : MediatR.IRequest<Guid>;

public record CreateOpportunityCommand(
    string Name,
    Guid? LeadId,
    Guid? CustomerId,
    string Stage,
    decimal Amount,
    DateTime ExpectedCloseDate,
    int? Probability,
    string? Notes
) : MediatR.IRequest<Guid>;
