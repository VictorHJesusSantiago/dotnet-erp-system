using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class WorkOrder : BaseEntity, IAuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal PlannedQuantity { get; set; }
    public decimal CompletedQuantity { get; set; }
    public decimal ScrapQuantity { get; set; }
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public Guid BOMId { get; set; }
    public BillOfMaterial BOM { get; set; } = null!;
    public Guid? WorkCenterId { get; set; }
    public WorkCenter? WorkCenter { get; set; }
    public WorkOrderStatus Status { get; set; }
    public WorkOrderPriority Priority { get; set; }
    public decimal EstimatedCost { get; set; }
    public decimal ActualCost { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public ICollection<WorkOrderOperation> Operations { get; set; } = new List<WorkOrderOperation>();
    public ICollection<WorkOrderMaterial> Materials { get; set; } = new List<WorkOrderMaterial>();
}

public enum WorkOrderStatus
{
    Draft,
    Planned,
    Released,
    InProgress,
    OnHold,
    Completed,
    Closed,
    Cancelled
}

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Urgent
}
