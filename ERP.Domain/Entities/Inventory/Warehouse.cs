using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class Warehouse : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid? ManagerId { get; set; }
    public WarehouseStatus Status { get; set; }
    public decimal TotalCapacity { get; set; }
    public decimal UsedCapacity { get; set; }
    public bool IsDefault { get; set; }
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<WarehouseZone> Zones { get; set; } = new List<WarehouseZone>();
}

public enum WarehouseStatus
{
    Active,
    Inactive,
    UnderMaintenance,
    Full
}
