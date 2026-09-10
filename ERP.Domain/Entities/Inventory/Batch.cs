using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class Batch : BaseEntity, IAuditableEntity
{
    public string BatchNumber { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public DateTime ManufactureDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal Quantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public string SupplierId { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public BatchStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}

public enum BatchStatus
{
    Active,
    Expired,
    Consumed,
    Quarantined
}
