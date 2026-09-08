using ERP.Application.DTOs.Inventory;
using MediatR;

namespace ERP.Application.Features.Inventory.Products.Queries;

public record GetProductsQuery(
    string? SearchTerm = null,
    Guid? CategoryId = null,
    bool? IsActive = null,
    bool? IsLowStock = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ProductListDto>>;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDetailDto>;

public record GetProductBySKUQuery(string SKU) : IRequest<ProductDetailDto>;

public record GetProductByBarcodeQuery(string Barcode) : IRequest<ProductDetailDto>;

public record GetProductStockQuery(Guid ProductId) : IRequest<IReadOnlyList<ProductStockDto>>;

public record GetLowStockProductsQuery(Guid? WarehouseId = null) : IRequest<IReadOnlyList<ProductListDto>>;

public record GetOutOfStockProductsQuery() : IRequest<IReadOnlyList<ProductListDto>>;

public record GetProductCategoriesQuery() : IRequest<IReadOnlyList<ProductCategoryDto>>;

public record GetProductCategoryByIdQuery(Guid Id) : IRequest<ProductCategoryDto>;

public record GetInventorySummaryQuery() : IRequest<InventorySummaryDto>;

public record ExportProductsQuery(string Format, List<string>? Columns = null, Guid? CategoryId = null) : IRequest<byte[]>;

public record GetStockMovementsQuery(
    Guid? ProductId = null,
    Guid? WarehouseId = null,
    string? MovementType = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<StockMovementDto>>;

public record GetBatchesQuery(
    Guid? ProductId = null,
    bool? OnlyActive = null
) : IRequest<IReadOnlyList<BatchDto>>;

public record GetBatchByIdQuery(Guid Id) : IRequest<BatchDto>;
