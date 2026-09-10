using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class WarehouseZone : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Capacity { get; set; }
    public decimal UsedCapacity { get; set; }
    public ZoneType Type { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}

public enum ZoneType
{
    Receiving,
    Storage,
    Picking,
    Packing,
    Shipping,
    Quarantine
}
