using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Campaign : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CampaignType Type { get; set; }
    public CampaignStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public decimal ActualCost { get; set; }
    public int ExpectedLeads { get; set; }
    public int ActualLeads { get; set; }
    public decimal ExpectedRevenue { get; set; }
    public decimal ActualRevenue { get; set; }
    public string TargetAudience { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public string? OwnerId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
}

public enum CampaignType
{
    Email,
    Social,
    Advertisement,
    Event,
    Webinar,
    DirectMail,
    Other
}

public enum CampaignStatus
{
    Planning,
    Active,
    Paused,
    Completed,
    Cancelled
}
