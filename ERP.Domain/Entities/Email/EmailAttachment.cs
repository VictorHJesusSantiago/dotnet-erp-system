using ERP.Domain.Common;

namespace ERP.Domain.Entities.Email;

public class EmailAttachment : BaseEntity
{
    public Guid EmailQueueId { get; set; }
    public EmailQueue EmailQueue { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public byte[]? FileContent { get; set; }
    public bool IsInline { get; set; }
    public string? ContentId { get; set; }
}
