using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class KPIValue : BaseEntity
{
    public Guid KPIId { get; set; }
    public KPI KPI { get; set; } = null!;
    public DateTime RecordDate { get; set; }
    public decimal Value { get; set; }
    public string? Period { get; set; }
    public string? RecordedBy { get; set; }
    public string? Notes { get; set; }
}
