using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class DocumentVersion : BaseEntity, IAuditableEntity
{
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    public int VersionNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ChangeNotes { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
    public bool IsCurrent { get; set; }
}
