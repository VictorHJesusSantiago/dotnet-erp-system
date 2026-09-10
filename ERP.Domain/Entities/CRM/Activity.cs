using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Activity : BaseEntity, IAuditableEntity
{
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ActivityType Type { get; set; }
    public ActivityPriority Priority { get; set; }
    public ActivityStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public Guid? OpportunityId { get; set; }
    public Opportunity? Opportunity { get; set; }
    public Guid? ContactId { get; set; }
    public Contact? Contact { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public string? Outcome { get; set; }
}

public enum ActivityType
{
    Call,
    Email,
    Meeting,
    Task,
    Note,
    Appointment
}

public enum ActivityPriority
{
    Low,
    Medium,
    High,
    Urgent
}

public enum ActivityStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}
