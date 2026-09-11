using ERP.Domain.Common;

namespace ERP.Domain.Entities.SupplyChain;

public class GoodsReceipt : BaseEntity, IAuditableEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public Guid? WarehouseId { get; set; }
    public string ReceivedBy { get; set; } = string.Empty;
    public GoodsReceiptStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? InspectedBy { get; set; }
    public DateTime? InspectedAt { get; set; }
    public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();
}

public enum GoodsReceiptStatus
{
    Draft,
    Inspected,
    Accepted,
    PartiallyAccepted,
    Rejected
}
