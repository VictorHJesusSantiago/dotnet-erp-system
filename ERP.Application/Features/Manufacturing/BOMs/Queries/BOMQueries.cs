using MediatR;

namespace ERP.Application.Features.Manufacturing.BOMs.Queries;

public record GetBOMsQuery(
    string? SearchTerm = null,
    Guid? ProductId = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<BOMListDto>>;

public record GetBOMByIdQuery(Guid Id) : IRequest<BOMDetailDto>;

public record GetBOMByCodeQuery(string Code) : IRequest<BOMDetailDto>;

public record GetBOMByProductQuery(Guid ProductId) : IRequest<BOMDetailDto>;

public record GetBOMCostQuery(Guid Id) : IRequest<BOMCostDto>;

public record ExportBOMsQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public class BOMListDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Version { get; set; }
    public decimal Quantity { get; set; }
    public int ItemCount { get; set; }
    public decimal TotalCost { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BOMDetailDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Version { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public decimal TotalCost { get; set; }
    public List<BOMItemDetailDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class BOMItemDetailDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSKU { get; set; }
    public decimal Quantity { get; set; }
    public decimal? ScrapRate { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string? Notes { get; set; }
}

public class BOMCostDto
{
    public Guid BOMId { get; set; }
    public string BOMName { get; set; } = string.Empty;
    public decimal DirectMaterialCost { get; set; }
    public decimal DirectLaborCost { get; set; }
    public decimal OverheadCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal CostPerUnit { get; set; }
    public List<BOMCostBreakdownDto> CostBreakdown { get; set; } = new();
}

public class BOMCostBreakdownDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Percentage { get; set; }
}
