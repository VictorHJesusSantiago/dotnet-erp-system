using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class KPITarget : BaseEntity, IAuditableEntity
{
    public Guid KPIId { get; set; }
    public KPI KPI { get; set; } = null!;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TargetValue { get; set; }
    public decimal ActualValue { get; set; }
    public decimal AchievementPercentage => TargetValue > 0 ? (ActualValue / TargetValue) * 100 : 0;
    public TargetStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
}

public enum TargetStatus
{
    OnTrack,
    AtRisk,
    Behind,
    Achieved,
    Exceeded
}
