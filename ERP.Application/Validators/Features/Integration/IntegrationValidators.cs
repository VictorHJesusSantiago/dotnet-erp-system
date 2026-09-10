using FluentValidation;

namespace ERP.Application.Validators.Features.Integration;

public class CreateWebhookCommandValidator : AbstractValidator<CreateWebhookCommand>
{
    public CreateWebhookCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Webhook name is required")
            .MaximumLength(100).WithMessage("Webhook name must not exceed 100 characters");

        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("URL is required")
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.Absolute))
            .WithMessage("Invalid URL format");

        RuleFor(x => x.Secret)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Secret))
            .WithMessage("Secret must not exceed 200 characters");

        RuleFor(x => x.Events)
            .NotEmpty().WithMessage("At least one event is required");
    }
}

public record CreateWebhookCommand(
    string Name,
    string Url,
    string? Secret,
    List<string> Events,
    bool IsActive
) : MediatR.IRequest<Guid>;

public class CreateExternalSystemCommandValidator : AbstractValidator<CreateExternalSystemCommand>
{
    public CreateExternalSystemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("System name is required")
            .MaximumLength(100).WithMessage("System name must not exceed 100 characters");

        RuleFor(x => x.SystemType)
            .NotEmpty().WithMessage("System type is required");

        RuleFor(x => x.ApiUrl)
            .NotEmpty().WithMessage("API URL is required")
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.Absolute))
            .WithMessage("Invalid API URL format");
    }
}

public record CreateExternalSystemCommand(
    string Name,
    string SystemType,
    string ApiUrl,
    string? ApiKey,
    string? Description,
    bool IsActive
) : MediatR.IRequest<Guid>;
