using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class BOMItem : BaseEntity
{
    public Guid BillOfMaterialId { get; set; }
    public BillOfMaterial BillOfMaterial { get; set; } = null!;
    public int LineNumber { get; set; }
    public string ComponentCode { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal ScrapPercentage { get; set; }
    public string? WarehouseId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsCritical { get; set; }
    public int LeadTimeDays { get; set; }
}
