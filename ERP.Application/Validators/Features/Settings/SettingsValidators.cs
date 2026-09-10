using FluentValidation;

namespace ERP.Application.Validators.Features.Settings;

public class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Company name is required")
            .MaximumLength(200).WithMessage("Company name must not exceed 200 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address");

        RuleFor(x => x.Phone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Phone must not exceed 20 characters");

        RuleFor(x => x.Website)
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.Absolute)).When(x => !string.IsNullOrEmpty(x.Website))
            .WithMessage("Invalid website URL");

        RuleFor(x => x.TaxRegistrationNumber)
            .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.TaxRegistrationNumber))
            .WithMessage("Tax registration number must not exceed 50 characters");
    }
}

public record UpdateCompanyCommand(
    string Name,
    string? Email,
    string? Phone,
    string? Website,
    string? Address,
    string? City,
    string? State,
    string? PostalCode,
    string? Country,
    string? TaxRegistrationNumber,
    string? RegistrationNumber,
    string? LogoUrl,
    string? CurrencyCode,
    string? TimeZone,
    string? DateFormat
) : MediatR.IRequest<Unit>;

public class CreateFiscalYearCommandValidator : AbstractValidator<CreateFiscalYearCommand>
{
    public CreateFiscalYearCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Fiscal year name is required")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required")
            .GreaterThan(x => x.StartDate).WithMessage("End date must be after start date");

        RuleFor(x => x)
            .Must(x => (x.EndDate - x.StartDate).Days >= 350 && (x.EndDate - x.StartDate).Days <= 380)
            .WithMessage("Fiscal year must be approximately 12 months");
    }
}

public record CreateFiscalYearCommand(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    bool IsCurrent
) : MediatR.IRequest<Guid>;

public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Branch code is required")
            .MaximumLength(20).WithMessage("Code must not exceed 20 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Branch name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address");
    }
}

public record CreateBranchCommand(
    string Code,
    string Name,
    string? Description,
    string? Address,
    string? City,
    string? State,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? Email,
    Guid? ManagerId
) : MediatR.IRequest<Guid>;
