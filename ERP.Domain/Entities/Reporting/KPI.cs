using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class KPI : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public KPIDataType DataType { get; set; }
    public string Formula { get; set; } = string.Empty;
    public string DataSource { get; set; } = string.Empty;
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public bool IsActive { get; set; } = true;
    public string? OwnerId { get; set; }
    public ICollection<KPITarget> Targets { get; set; } = new List<KPITarget>();
    public ICollection<KPIValue> Values { get; set; } = new List<KPIValue>();
}

public enum KPIDataType
{
    Decimal,
    Integer,
    Percentage,
    Currency,
    Boolean
}
