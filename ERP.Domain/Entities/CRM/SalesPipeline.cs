using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class SalesPipeline : BaseEntity, IAuditableEntity
{
    public Guid OpportunityId { get; set; }
    public Opportunity Opportunity { get; set; } = null!;
    public string StageName { get; set; } = string.Empty;
    public int StageOrder { get; set; }
    public decimal Amount { get; set; }
    public decimal Probability { get; set; }
    public DateTime EnteredDate { get; set; }
    public DateTime? ExitedDate { get; set; }
    public string? MovedBy { get; set; }
    public string Notes { get; set; } = string.Empty;
}
