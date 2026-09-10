using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class WorkOrderOperation : BaseEntity
{
    public Guid WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public int SequenceNumber { get; set; }
    public string OperationName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? WorkCenterId { get; set; }
    public WorkCenter? WorkCenter { get; set; }
    public decimal PlannedSetupTime { get; set; }
    public decimal PlannedRunTime { get; set; }
    public decimal ActualSetupTime { get; set; }
    public decimal ActualRunTime { get; set; }
    public decimal QuantityCompleted { get; set; }
    public decimal QuantityScrapped { get; set; }
    public OperationStatus Status { get; set; }
    public string? PerformedBy { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum OperationStatus
{
    Pending,
    InProgress,
    Completed,
    OnHold,
    Cancelled
}
