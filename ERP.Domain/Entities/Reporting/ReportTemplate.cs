using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class ReportTemplate : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TemplateType { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? CreatedBy { get; set; }
    public int Version { get; set; }
    public string Parameters { get; set; } = string.Empty;
}
