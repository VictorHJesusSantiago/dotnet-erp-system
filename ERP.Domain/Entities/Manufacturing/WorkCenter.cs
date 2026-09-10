using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class WorkCenter : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkCenterType Type { get; set; }
    public string Location { get; set; } = string.Empty;
    public decimal Capacity { get; set; }
    public string CapacityUnit { get; set; } = string.Empty;
    public decimal EfficiencyRate { get; set; }
    public decimal CostPerHour { get; set; }
    public WorkCenterStatus Status { get; set; }
    public string? SupervisorId { get; set; }
    public int? CurrentWorkOrderId { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

public enum WorkCenterType
{
    Machine,
    Labor,
    Outsourced,
    QualityCheck
}

public enum WorkCenterStatus
{
    Available,
    Busy,
    UnderMaintenance,
    OutOfService
}
