using MediatR;

namespace ERP.Application.Features.CRM.Campaigns.Queries;

public record GetCampaignsQuery(
    string? SearchTerm = null,
    string? Status = null,
    string? CampaignType = null,
    DateTime? StartDateFrom = null,
    DateTime? StartDateTo = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<CampaignListDto>>;

public record GetCampaignByIdQuery(Guid Id) : IRequest<CampaignDetailDto>;

public record GetCampaignMembersQuery(Guid CampaignId) : IRequest<IReadOnlyList<CampaignMemberDto>>;

public record GetCampaignStatisticsQuery(Guid CampaignId) : IRequest<CampaignStatisticsDto>;

public record ExportCampaignsQuery(string Format, List<string>? Columns = null, string? Status = null) : IRequest<byte[]>;

public class CampaignListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CampaignType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal ActualCost { get; set; }
    public int LeadsGenerated { get; set; }
    public int OpportunitiesCreated { get; set; }
    public decimal Revenue { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CampaignDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CampaignType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal ActualCost { get; set; }
    public string? Description { get; set; }
    public string? TargetAudience { get; set; }
    public List<string> Channels { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public CampaignStatisticsDto Statistics { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class CampaignMemberDto
{
    public Guid ContactId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? MemberStatus { get; set; }
    public DateTime AddedAt { get; set; }
}

public class CampaignStatisticsDto
{
    public int TotalMembers { get; set; }
    public int LeadsGenerated { get; set; }
    public int OpportunitiesCreated { get; set; }
    public int WonOpportunities { get; set; }
    public decimal Revenue { get; set; }
    public decimal ROI { get; set; }
    public decimal ConversionRate { get; set; }
    public decimal CostPerLead { get; set; }
    public decimal CostPerOpportunity { get; set; }
}
