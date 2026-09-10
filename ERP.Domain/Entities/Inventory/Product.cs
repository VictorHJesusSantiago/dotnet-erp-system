using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class Product : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public ProductCategory Category { get; set; } = null!;
    public string Unit { get; set; } = string.Empty;
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderLevel { get; set; }
    public int LeadTimeDays { get; set; }
    public string WarehouseId { get; set; } = string.Empty;
    public ProductStatus Status { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Weight { get; set; } = string.Empty;
    public string Dimensions { get; set; } = string.Empty;
    public bool IsSerialized { get; set; }
    public bool IsBatchTracked { get; set; }
    public bool IsExpired { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal TaxRate { get; set; }
    public string? BarcodeType { get; set; }
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<Batch> Batches { get; set; } = new List<Batch>();
    public ICollection<SerialNumber> SerialNumbers { get; set; } = new List<SerialNumber>();
}

public enum ProductStatus
{
    Active,
    Inactive,
    Discontinued,
    OutOfStock
}
