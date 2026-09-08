using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Features.CRM.Leads.Commands;

public record CreateLeadCommand(
    string Name,
    string? Email,
    string? Phone,
    string? Company,
    string Source,
    string? Industry,
    decimal? EstimatedValue,
    string? Notes
) : IRequest<Guid>;

public record UpdateLeadCommand(
    Guid Id,
    string Name,
    string? Email,
    string? Phone,
    string? Company,
    string Source,
    string? Industry,
    string Status,
    decimal? EstimatedValue,
    string? Notes
) : IRequest<Unit>;

public record DeleteLeadCommand(Guid Id) : IRequest<Unit>;

public record ConvertLeadCommand(
    Guid Id,
    string? CustomerName,
    string? OpportunityName,
    decimal? OpportunityAmount,
    DateTime? ExpectedCloseDate
) : IRequest<(Guid CustomerId, Guid OpportunityId)>;

public record QualifyLeadCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record DisqualifyLeadCommand(Guid Id, string Reason) : IRequest<Unit>;

public record AssignLeadCommand(Guid Id, Guid UserId, string? Notes) : IRequest<Unit>;

public record MergeLeadsCommand(Guid PrimaryLeadId, Guid MergeLeadId) : IRequest<Unit>;
