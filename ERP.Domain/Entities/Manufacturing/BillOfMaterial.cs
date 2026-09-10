using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class BillOfMaterial : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Version { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public BOMStatus Status { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal EstimatedCost { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public ICollection<BOMItem> Items { get; set; } = new List<BOMItem>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

public enum BOMStatus
{
    Draft,
    Active,
    Inactive,
    Obsolete
}
