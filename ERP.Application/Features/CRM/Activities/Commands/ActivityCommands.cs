using MediatR;

namespace ERP.Application.Features.CRM.Activities.Commands;

public record CreateActivityCommand(
    string Type,
    string Subject,
    string? Description,
    DateTime ActivityDate,
    DateTime? DueDate,
    Guid? RelatedToLeadId,
    Guid? RelatedToOpportunityId,
    Guid? RelatedToCustomerId,
    Guid? AssignedToId,
    string Priority,
    string Status
) : IRequest<Guid>;

public record UpdateActivityCommand(
    Guid Id,
    string Subject,
    string? Description,
    DateTime ActivityDate,
    DateTime? DueDate,
    string Priority,
    string Status,
    string? Outcome
) : IRequest<Unit>;

public record DeleteActivityCommand(Guid Id) : IRequest<Unit>;

public record CompleteActivityCommand(Guid Id, string? Outcome, string? Notes) : IRequest<Unit>;

public record CancelActivityCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record RescheduleActivityCommand(Guid Id, DateTime NewDate, string? Reason) : IRequest<Unit>;
