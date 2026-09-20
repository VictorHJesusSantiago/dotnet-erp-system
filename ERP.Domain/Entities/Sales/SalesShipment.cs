using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class SalesShipment : BaseEntity, IAuditableEntity
{
    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    public string ShipmentNumber { get; set; } = string.Empty;
    public DateTime ShipmentDate { get; set; }
    public string Carrier { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public SalesShipmentStatus Status { get; set; }
}

public enum SalesShipmentStatus
{
    Pending,
    Shipped,
    Delivered,
    Returned,
    Cancelled
}
