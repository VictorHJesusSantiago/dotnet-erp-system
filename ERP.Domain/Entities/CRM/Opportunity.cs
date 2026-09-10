using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Opportunity : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string ContactId { get; set; } = string.Empty;
    public OpportunityStage Stage { get; set; }
    public decimal Amount { get; set; }
    public decimal? Probability { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public string? AssignedTo { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CompetitorNotes { get; set; } = string.Empty;
    public string LossReason { get; set; } = string.Empty;
    public OpportunityStatus Status { get; set; }
    public DateTime? ClosedDate { get; set; }
    public decimal? ActualRevenue { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<SalesPipeline> PipelineStages { get; set; } = new List<SalesPipeline>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

public enum OpportunityStage
{
    Prospecting,
    Qualification,
    NeedsAnalysis,
    Proposal,
    Negotiation,
    ClosedWon,
    ClosedLost
}

public enum OpportunityStatus
{
    Open,
    Won,
    Lost,
    Abandoned
}
