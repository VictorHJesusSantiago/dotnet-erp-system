using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class DocumentTemplate : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid DocumentTypeId { get; set; }
    public string TemplateContent { get; set; } = string.Empty;
    public string? TemplateFilePath { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int UsageCount { get; set; }
    public string? CreatedBy { get; set; }
}
