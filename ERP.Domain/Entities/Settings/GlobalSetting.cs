using ERP.Domain.Common;

namespace ERP.Domain.Entities.Settings;

public class GlobalSetting : BaseEntity, IAuditableEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;
    public string? DefaultValue { get; set; }
    public string? ValidationRule { get; set; }
}
