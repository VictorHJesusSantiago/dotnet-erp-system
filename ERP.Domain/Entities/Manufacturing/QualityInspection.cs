using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class QualityInspection : BaseEntity
{
    public Guid QualityControlId { get; set; }
    public QualityControl QualityControl { get; set; } = null!;
    public string ParameterName { get; set; } = string.Empty;
    public string ExpectedValue { get; set; } = string.Empty;
    public string ActualValue { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal MinTolerance { get; set; }
    public decimal MaxTolerance { get; set; }
    public InspectionResult Result { get; set; }
    public string? Notes { get; set; }
    public string? InspectorId { get; set; }
    public DateTime InspectionDate { get; set; }
}

public enum InspectionResult
{
    Pass,
    Fail,
    Conditional
}
