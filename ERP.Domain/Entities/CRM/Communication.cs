using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Communication : BaseEntity, IAuditableEntity
{
    public Guid ContactId { get; set; }
    public Contact Contact { get; set; } = null!;
    public CommunicationType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CommunicationDate { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string? PerformedBy { get; set; }
    public string? Outcome { get; set; }
    public string? FollowUpDate { get; set; }
    public string? AttachmentUrl { get; set; }
    public CommunicationStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum CommunicationType
{
    Email,
    Phone,
    Meeting,
    SMS,
    Note,
    Other
}

public enum CommunicationStatus
{
    Draft,
    Sent,
    Received,
    Completed
}
