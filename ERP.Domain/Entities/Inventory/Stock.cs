using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class Stock : BaseEntity, IAuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public Guid? ZoneId { get; set; }
    public WarehouseZone? Zone { get; set; }
    public string? BinLocation { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal QuantityReserved { get; set; }
    public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    public decimal QuantityOnOrder { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime? LastReceivedDate { get; set; }
    public DateTime? LastIssuedDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? BatchNumber { get; set; }
    public StockStatus Status { get; set; }
    public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();
}

public enum StockStatus
{
    Available,
    Reserved,
    Quarantined,
    Damaged,
    Expired
}
