using ERP.Application.DTOs.Inventory;
using MediatR;

namespace ERP.Application.Features.Inventory.Products.Commands;

public record CreateProductCommand(
    string SKU,
    string Name,
    string? Description,
    Guid? CategoryId,
    string? Brand,
    string? Model,
    string? Barcode,
    decimal UnitPrice,
    decimal? CostPrice,
    string Currency,
    string Unit,
    int ReorderLevel,
    int ReorderQuantity,
    bool IsSerialized,
    bool IsBatchTracked
) : IRequest<Guid>;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid? CategoryId,
    string? Brand,
    string? Model,
    string? Barcode,
    decimal UnitPrice,
    decimal? CostPrice,
    string Unit,
    int ReorderLevel,
    int ReorderQuantity
) : IRequest<Unit>;

public record DeleteProductCommand(Guid Id) : IRequest<Unit>;

public record DeactivateProductCommand(Guid Id) : IRequest<Unit>;

public record ReactivateProductCommand(Guid Id) : IRequest<Unit>;

public record AdjustStockCommand(
    Guid ProductId,
    Guid WarehouseId,
    int Quantity,
    string Reason,
    string? Notes
) : IRequest<Unit>;

public record TransferStockCommand(
    Guid ProductId,
    Guid FromWarehouseId,
    Guid ToWarehouseId,
    int Quantity,
    string? BatchNumber,
    string? Notes
) : IRequest<Guid>;

public record BulkImportProductsCommand(byte[] FileContent, string Format) : IRequest<BulkImportResult>;

public record UpdateProductPriceCommand(Guid Id, decimal UnitPrice, decimal? CostPrice) : IRequest<Unit>;

public record UpdateReorderLevelCommand(Guid Id, int ReorderLevel, int ReorderQuantity) : IRequest<Unit>;
