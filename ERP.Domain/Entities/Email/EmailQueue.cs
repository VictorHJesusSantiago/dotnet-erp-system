using ERP.Domain.Common;

namespace ERP.Domain.Entities.Email;

public class EmailQueue : BaseEntity, IAuditableEntity
{
    public Guid? TemplateId { get; set; }
    public EmailTemplate? Template { get; set; }
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Cc { get; set; }
    public string? Bcc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; }
    public int Priority { get; set; }
    public EmailStatus Status { get; set; }
    public int Attempts { get; set; }
    public int MaxAttempts { get; set; } = 3;
    public DateTime? ScheduledDate { get; set; }
    public DateTime? SentDate { get; set; }
    public string? ErrorMessage { get; set; }
    public string? MessageId { get; set; }
    public string? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
    public ICollection<EmailAttachment> Attachments { get; set; } = new List<EmailAttachment>();
}

public enum EmailStatus
{
    Pending,
    Processing,
    Sent,
    Failed,
    Cancelled
}
