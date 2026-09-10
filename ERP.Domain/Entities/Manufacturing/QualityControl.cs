using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class QualityControl : BaseEntity, IAuditableEntity
{
    public string ControlNumber { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public QualityControlType Type { get; set; }
    public Guid? WorkOrderId { get; set; }
    public WorkOrder? WorkOrder { get; set; }
    public decimal SampleSize { get; set; }
    public decimal TestedQuantity { get; set; }
    public decimal PassedQuantity { get; set; }
    public decimal FailedQuantity { get; set; }
    public QualityStatus OverallStatus { get; set; }
    public DateTime InspectionDate { get; set; }
    public string? InspectorId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<QualityInspection> Inspections { get; set; } = new List<QualityInspection>();
}

public enum QualityControlType
{
    Incoming,
    InProcess,
    Final,
    Random
}

public enum QualityStatus
{
    Pending,
    Passed,
    Failed,
    Conditional
}
