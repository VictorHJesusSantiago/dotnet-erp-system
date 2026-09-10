using ERP.Domain.Common;

namespace ERP.Domain.Entities.Email;

public class EmailLog : BaseEntity
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Cc { get; set; }
    public string? Bcc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public EmailLogStatus Status { get; set; }
    public DateTime SentDate { get; set; }
    public string? MessageId { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SmtpResponse { get; set; }
    public bool IsOpened { get; set; }
    public DateTime? OpenedDate { get; set; }
    public bool IsClicked { get; set; }
    public DateTime? ClickedDate { get; set; }
    public string? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
}

public enum EmailLogStatus
{
    Sent,
    Delivered,
    Bounced,
    Opened,
    Clicked,
    Failed
}
