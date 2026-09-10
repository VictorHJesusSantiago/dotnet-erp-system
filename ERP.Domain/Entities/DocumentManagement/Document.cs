using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class Document : BaseEntity, IAuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Version { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public string? OwnerId { get; set; }
    public string? Department { get; set; }
    public string Tags { get; set; } = string.Empty;
    public bool IsConfidential { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public Guid? FolderId { get; set; }
    public DocumentFolder? Folder { get; set; }
    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();
    public ICollection<DocumentApproval> Approvals { get; set; } = new List<DocumentApproval>();
}

public enum DocumentStatus
{
    Draft,
    UnderReview,
    Approved,
    Published,
    Archived,
    Expired
}
