using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class SerialNumber : BaseEntity, IAuditableEntity
{
    public string SerialNumberValue { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid WarehouseId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? ManufactureDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? WarrantyExpiryDate { get; set; }
    public string? CurrentOwnerId { get; set; }
    public string? LastKnownLocation { get; set; }
    public ICollection<SerialNumberHistory> History { get; set; } = new List<SerialNumberHistory>();
}
