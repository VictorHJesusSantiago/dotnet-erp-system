namespace ERP.Application.DTOs.Inventory;

public class ProductListDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public int TotalStock { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsLowStock => TotalStock <= ReorderLevel;
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public string? Barcode { get; set; }
}

public class ProductDetailDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Barcode { get; set; }
    public string? SerialNumber { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public string Unit { get; set; } = "Piece";
    public decimal? Weight { get; set; }
    public string? WeightUnit { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public string? DimensionUnit { get; set; }
    public int ReorderLevel { get; set; }
    public int ReorderQuantity { get; set; }
    public int TotalStock { get; set; }
    public int ReservedStock { get; set; }
    public int AvailableStock => TotalStock - ReservedStock;
    public bool IsActive { get; set; }
    public bool IsSerialized { get; set; }
    public bool IsBatchTracked { get; set; }
    public decimal? MinimumOrderQuantity { get; set; }
    public decimal? MaximumOrderQuantity { get; set; }
    public List<ProductVariantDto> Variants { get; set; } = new();
    public List<ProductStockDto> StockByWarehouse { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class ProductVariantDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Size { get; set; }
    public string? Material { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public string? Barcode { get; set; }
    public bool IsActive { get; set; }
}

public class ProductStockDto
{
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity => Quantity - ReservedQuantity;
    public string? Zone { get; set; }
    public string? Bin { get; set; }
}

public class ProductCategoryDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public string? ParentCategory { get; set; }
    public string? ImageUrl { get; set; }
    public int ProductCount { get; set; }
    public bool IsActive { get; set; }
}

public class WarehouseDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public AddressDto? Address { get; set; }
    public string? Manager { get; set; }
    public int TotalCapacity { get; set; }
    public int UsedCapacity { get; set; }
    public int ZoneCount { get; set; }
    public bool IsActive { get; set; }
    public List<WarehouseZoneDto> Zones { get; set; } = new();
}

public class WarehouseZoneDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ZoneType { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int UsedCapacity { get; set; }
    public bool IsActive { get; set; }
}

public class StockMovementDto
{
    public Guid Id { get; set; }
    public string MovementNumber { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public Guid FromWarehouseId { get; set; }
    public string FromWarehouse { get; set; } = string.Empty;
    public Guid ToWarehouseId { get; set; }
    public string ToWarehouse { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime MovementDate { get; set; }
    public string? PerformedBy { get; set; }
}

public class StockDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity => Quantity - ReservedQuantity;
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal? UnitCost { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class BatchDto
{
    public Guid Id { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime ManufacturingDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int InitialQuantity { get; set; }
    public int CurrentQuantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Supplier { get; set; }
    public decimal? CostPerUnit { get; set; }
}

public class InventorySummaryDto
{
    public int TotalProducts { get; set; }
    public int TotalStockValue { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int OverStockProducts { get; set; }
    public List<ChartDataDto> StockByCategory { get; set; } = new();
    public List<ChartDataDto> StockByWarehouse { get; set; } = new();
    public List<ChartDataDto> TopMovers { get; set; } = new();
}
