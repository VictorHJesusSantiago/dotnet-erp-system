using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class SalesTarget : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public string? SalesRepId { get; set; }
    public Guid? DepartmentId { get; set; }
    public decimal TargetAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal AchievementPercentage => TargetAmount > 0 ? (ActualAmount / TargetAmount) * 100 : 0;
    public string Currency { get; set; } = "USD";
    public TargetStatus Status { get; set; }
    public string? Notes { get; set; }
}

public enum TargetStatus
{
    Active,
    Achieved,
    Exceeded,
    Failed
}
