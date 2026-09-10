using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class DocumentType : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; } = true;
    public int RetentionDays { get; set; }
    public string? DefaultFolder { get; set; }
    public string AllowedExtensions { get; set; } = string.Empty;
    public long MaxFileSize { get; set; }
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
