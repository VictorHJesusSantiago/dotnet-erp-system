using MediatR;

namespace ERP.Application.Features.CRM.Opportunities.Queries;

public record GetOpportunitiesQuery(
    string? SearchTerm = null,
    string? Stage = null,
    Guid? CustomerId = null,
    Guid? AssignedToId = null,
    DateTime? CloseDateFrom = null,
    DateTime? CloseDateTo = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<OpportunityListDto>>;

public record GetOpportunityByIdQuery(Guid Id) : IRequest<OpportunityDetailDto>;

public record GetOpportunityStatisticsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<OpportunityStatisticsDto>;

public record GetPipelineQuery() : IRequest<PipelineDto>;

public record GetWinRateQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<WinRateDto>;

public record ExportOpportunitiesQuery(string Format, List<string>? Columns = null, string? Stage = null) : IRequest<byte[]>;

public class OpportunityListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string Stage { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal WeightedAmount { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public int? Probability { get; set; }
    public string? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OpportunityDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? LeadId { get; set; }
    public string? LeadName { get; set; }
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string Stage { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public int? Probability { get; set; }
    public decimal WeightedAmount => Amount * (Probability ?? 0) / 100m;
    public string? Notes { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? AssignedToId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OpportunityContactDto> Contacts { get; set; } = new();
    public List<OpportunityActivityDto> Activities { get; set; } = new();
}

public class OpportunityContactDto
{
    public Guid ContactId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public class OpportunityActivityDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; }
    public string? PerformedBy { get; set; }
}

public class OpportunityStatisticsDto
{
    public int TotalOpportunities { get; set; }
    public int OpenOpportunities { get; set; }
    public int WonOpportunities { get; set; }
    public int LostOpportunities { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal WonAmount { get; set; }
    public decimal LostAmount { get; set; }
    public decimal WeightedPipeline { get; set; }
    public decimal AverageDealSize { get; set; }
    public decimal AverageSalesCycle { get; set; }
    public List<PipelineStageDto> ByStage { get; set; } = new();
}

public class PipelineStageDto
{
    public string Stage { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal WeightedAmount { get; set; }
}

public class PipelineDto
{
    public decimal TotalPipelineValue { get; set; }
    public decimal WeightedPipelineValue { get; set; }
    public int TotalOpportunities { get; set; }
    public List<PipelineStageDto> Stages { get; set; } = new();
}

public class WinRateDto
{
    public decimal WinRate { get; set; }
    public decimal LossRate { get; set; }
    public int TotalClosed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
    public decimal AverageWonAmount { get; set; }
    public decimal AverageLostAmount { get; set; }
    public List<ChartDataDto> WinRateByMonth { get; set; } = new();
}

public class ChartDataDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string? Color { get; set; }
}
