using MediatR;

namespace ERP.Application.Features.CRM.Opportunities.Commands;

public record CreateOpportunityCommand(
    string Name,
    Guid? LeadId,
    Guid? CustomerId,
    string Stage,
    decimal Amount,
    DateTime ExpectedCloseDate,
    int? Probability,
    string? Notes
) : IRequest<Guid>;

public record UpdateOpportunityCommand(
    Guid Id,
    string Name,
    string Stage,
    decimal Amount,
    DateTime ExpectedCloseDate,
    int? Probability,
    string? Notes
) : IRequest<Unit>;

public record DeleteOpportunityCommand(Guid Id) : IRequest<Unit>;

public record MoveStageCommand(
    Guid Id,
    string NewStage,
    string? Notes,
    decimal? UpdatedAmount = null,
    DateTime? UpdatedCloseDate = null
) : IRequest<Unit>;

public record WinOpportunityCommand(Guid Id, decimal FinalAmount, string? Notes) : IRequest<Unit>;

public record LoseOpportunityCommand(Guid Id, string Reason, string? CompetitorName = null) : IRequest<Unit>;

public record ReopenOpportunityCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record AssignOpportunityCommand(Guid Id, Guid UserId, string? Notes) : IRequest<Unit>;

public record AddOpportunityContactCommand(Guid OpportunityId, Guid ContactId, string Role) : IRequest<Unit>;

public record RemoveOpportunityContactCommand(Guid OpportunityId, Guid ContactId) : IRequest<Unit>;
