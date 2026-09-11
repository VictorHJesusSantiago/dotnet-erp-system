using ERP.Domain.Common;

namespace ERP.Domain.Entities.SupplyChain;

public class SupplierProduct : BaseEntity
{
    public Guid SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SupplierProductCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal MinOrderQuantity { get; set; }
    public int LeadTimeDays { get; set; }
    public bool IsPreferred { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
    public decimal LastPurchasePrice { get; set; }
}
