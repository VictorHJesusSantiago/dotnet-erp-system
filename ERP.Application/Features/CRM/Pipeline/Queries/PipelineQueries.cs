using MediatR;

namespace ERP.Application.Features.CRM.Pipeline.Queries;

public record GetPipelinesQuery() : IRequest<IReadOnlyList<PipelineDto>>;

public record GetPipelineByIdQuery(Guid Id) : IRequest<PipelineDetailDto>;

public record GetPipelineBoardQuery(Guid PipelineId) : IRequest<PipelineBoardDto>;

public record GetPipelineStatisticsQuery(
    Guid PipelineId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<PipelineStatisticsDto>;

public class PipelineDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public int StageCount { get; set; }
    public int OpportunityCount { get; set; }
    public bool IsActive { get; set; }
}

public class PipelineDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public List<PipelineStageDetailDto> Stages { get; set; } = new();
}

public class PipelineStageDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public int Probability { get; set; }
    public string? Color { get; set; }
    public int OpportunityCount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class PipelineBoardDto
{
    public Guid PipelineId { get; set; }
    public string PipelineName { get; set; } = string.Empty;
    public List<PipelineBoardStageDto> Stages { get; set; } = new();
}

public class PipelineBoardStageDto
{
    public Guid StageId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int Probability { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PipelineBoardOpportunityDto> Opportunities { get; set; } = new();
}

public class PipelineBoardOpportunityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public string? AssignedTo { get; set; }
    public int DaysInStage { get; set; }
}

public class PipelineStatisticsDto
{
    public Guid PipelineId { get; set; }
    public string PipelineName { get; set; } = string.Empty;
    public decimal TotalValue { get; set; }
    public decimal WeightedValue { get; set; }
    public int TotalOpportunities { get; set; }
    public int AverageDealSize { get; set; }
    public decimal AverageSalesCycle { get; set; }
    public List<ChartDataDto> ValueByStage { get; set; } = new();
    public List<ChartDataDto> OpportunitiesByStage { get; set; } = new();
}

public class ChartDataDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string? Color { get; set; }
}
