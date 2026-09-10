using ERP.Domain.Common;

namespace ERP.Domain.Entities.Settings;

public class ModuleSetting : BaseEntity, IAuditableEntity
{
    public string Module { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public Guid? BranchId { get; set; }
    public string? DefaultValue { get; set; }
}
