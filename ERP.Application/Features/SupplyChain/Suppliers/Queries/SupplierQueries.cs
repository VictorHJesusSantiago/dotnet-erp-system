using ERP.Application.DTOs.SupplyChain;
using MediatR;

namespace ERP.Application.Features.SupplyChain.Suppliers.Queries;

public record GetSuppliersQuery(
    string? SearchTerm = null,
    bool? IsActive = null,
    string? Industry = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<SupplierListDto>>;

public record GetSupplierByIdQuery(Guid Id) : IRequest<SupplierDetailDto>;

public record GetSupplierByCodeQuery(string Code) : IRequest<SupplierDetailDto>;

public record GetSupplierProductsQuery(Guid SupplierId) : IRequest<IReadOnlyList<SupplierProductDto>>;

public record GetPreferredSuppliersQuery(Guid ProductId) : IRequest<IReadOnlyList<SupplierListDto>>;

public record GetSupplierPerformanceQuery(
    Guid SupplierId,
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<SupplierPerformanceDto>;

public record ExportSuppliersQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public class SupplierListDto
{
    public Guid Id { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Industry { get; set; }
    public decimal TotalPurchases { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int ProductCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SupplierDetailDto
{
    public Guid Id { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? Industry { get; set; }
    public string? TaxRegistrationNumber { get; set; }
    public AddressDto? Address { get; set; }
    public int PaymentTermsDays { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public List<SupplierProductDto> Products { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class SupplierProductDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSKU { get; set; }
    public string? SupplierProductCode { get; set; }
    public decimal UnitPrice { get; set; }
    public int LeadTimeDays { get; set; }
    public int MinOrderQuantity { get; set; }
    public bool IsPreferred { get; set; }
}

public class SupplierPerformanceDto
{
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal OnTimeDeliveryRate { get; set; }
    public decimal QualityRate { get; set; }
    public decimal AverageLeadTime { get; set; }
    public decimal TotalPurchases { get; set; }
    public int TotalOrders { get; set; }
    public decimal DefectRate { get; set; }
    public List<ChartDataDto> MonthlyPerformance { get; set; } = new();
}
