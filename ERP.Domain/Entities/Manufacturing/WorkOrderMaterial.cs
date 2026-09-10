using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class WorkOrderMaterial : BaseEntity
{
    public Guid WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public string ComponentCode { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public string? WarehouseId { get; set; }
    public MaterialIssueStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum MaterialIssueStatus
{
    Pending,
    PartiallyIssued,
    Issued,
    Returned
}
