using MediatR;

namespace ERP.Application.Features.CRM.Leads.Queries;

public record GetLeadsQuery(
    string? SearchTerm = null,
    string? Status = null,
    string? Source = null,
    Guid? AssignedToId = null,
    DateTime? CreatedFrom = null,
    DateTime? CreatedTo = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<LeadListDto>>;

public record GetLeadByIdQuery(Guid Id) : IRequest<LeadDetailDto>;

public record GetLeadStatisticsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<LeadStatisticsDto>;

public record GetLeadsBySourceQuery() : IRequest<IReadOnlyList<LeadSourceDto>>;

public record GetLeadsByStatusQuery() : IRequest<IReadOnlyList<LeadStatusDto>>;

public record ExportLeadsQuery(string Format, List<string>? Columns = null, string? Status = null) : IRequest<byte[]>;

public class LeadListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? EstimatedValue { get; set; }
    public string? AssignedTo { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LeadDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Industry { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? EstimatedValue { get; set; }
    public int Score { get; set; }
    public string? Notes { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? AssignedToId { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<LeadActivityDto> Activities { get; set; } = new();
}

public class LeadActivityDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; }
    public string? PerformedBy { get; set; }
}

public class LeadStatisticsDto
{
    public int TotalLeads { get; set; }
    public int NewLeads { get; set; }
    public int QualifiedLeads { get; set; }
    public int ConvertedLeads { get; set; }
    public int LostLeads { get; set; }
    public decimal ConversionRate { get; set; }
    public decimal TotalEstimatedValue { get; set; }
    public decimal AverageLeadValue { get; set; }
    public List<LeadSourceDto> BySource { get; set; } = new();
    public List<LeadStatusDto> ByStatus { get; set; } = new();
}

public class LeadSourceDto
{
    public string Source { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalValue { get; set; }
}

public class LeadStatusDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalValue { get; set; }
}
