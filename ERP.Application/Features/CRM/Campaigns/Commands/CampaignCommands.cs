using MediatR;

namespace ERP.Application.Features.CRM.Campaigns.Commands;

public record CreateCampaignCommand(
    string Name,
    string CampaignType,
    DateTime StartDate,
    DateTime? EndDate,
    decimal? Budget,
    string? Description,
    string? TargetAudience,
    List<string> Channels
) : IRequest<Guid>;

public record UpdateCampaignCommand(
    Guid Id,
    string Name,
    string CampaignType,
    DateTime StartDate,
    DateTime? EndDate,
    decimal? Budget,
    string? Description,
    string? TargetAudience,
    List<string> Channels
) : IRequest<Unit>;

public record DeleteCampaignCommand(Guid Id) : IRequest<Unit>;

public record StartCampaignCommand(Guid Id) : IRequest<Unit>;

public record PauseCampaignCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ResumeCampaignCommand(Guid Id) : IRequest<Unit>;

public record CompleteCampaignCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record CancelCampaignCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record AddCampaignMemberCommand(
    Guid CampaignId,
    Guid ContactId,
    string? MemberStatus
) : IRequest<Unit>;

public record RemoveCampaignMemberCommand(Guid CampaignId, Guid ContactId) : IRequest<Unit>;
