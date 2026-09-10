using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class StockMovement : BaseEntity, IAuditableEntity
{
    public string MovementNumber { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid FromWarehouseId { get; set; }
    public Warehouse FromWarehouse { get; set; } = null!;
    public Guid ToWarehouseId { get; set; }
    public Warehouse ToWarehouse { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public string ReferenceType { get; set; } = string.Empty;
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime MovementDate { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public StockMovementStatus Status { get; set; }
}

public enum StockMovementType
{
    Receipt,
    Issue,
    Transfer,
    Adjustment,
    Return,
    Scrap
}

public enum StockMovementStatus
{
    Draft,
    Confirmed,
    Completed,
    Cancelled
}
