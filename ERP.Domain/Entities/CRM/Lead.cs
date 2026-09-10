using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Lead : BaseEntity, IAuditableEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public LeadStatus Status { get; set; }
    public LeadRating Rating { get; set; }
    public decimal? EstimatedValue { get; set; }
    public string? AssignedTo { get; set; }
    public DateTime? FirstContactDate { get; set; }
    public DateTime? LastContactDate { get; set; }
    public DateTime? ConvertedDate { get; set; }
    public Guid? ConvertedCustomerId { get; set; }
    public Guid? ConvertedOpportunityId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string CampaignId { get; set; } = string.Empty;
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

public enum LeadSource
{
    Website,
    Phone,
    Email,
    SocialMedia,
    Referral,
    Advertisement,
    Event,
    Other
}

public enum LeadStatus
{
    New,
    Contacted,
    Qualified,
    Unqualified,
    Converted,
    Lost
}

public enum LeadRating
{
    Hot,
    Warm,
    Cold
}
