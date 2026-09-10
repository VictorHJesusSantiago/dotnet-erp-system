using ERP.Domain.Common;

namespace ERP.Domain.Entities.Email;

public class EmailTemplate : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public int UsageCount { get; set; }
    public string? Description { get; set; }
    public string? FromAddress { get; set; }
    public string? CcAddresses { get; set; }
    public string? BccAddresses { get; set; }
    public string? Attachments { get; set; }
    public ICollection<EmailQueue> QueuedEmails { get; set; } = new List<EmailQueue>();
}
