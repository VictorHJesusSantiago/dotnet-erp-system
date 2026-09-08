using MediatR;

namespace ERP.Application.Features.SupplyChain.PurchaseOrders.Queries;

public record GetPurchaseOrdersQuery(
    string? SearchTerm = null,
    Guid? SupplierId = null,
    string? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<PurchaseOrderListDto>>;

public record GetPurchaseOrderByIdQuery(Guid Id) : IRequest<PurchaseOrderDetailDto>;

public record GetPurchaseOrderByNumberQuery(string OrderNumber) : IRequest<PurchaseOrderDetailDto>;

public record GetPurchaseOrderStatisticsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<PurchaseOrderStatisticsDto>;

public record ExportPurchaseOrdersQuery(
    string Format,
    List<string>? Columns = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null
) : IRequest<byte[]>;

public class PurchaseOrderListDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
}

public class PurchaseOrderDetailDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public string? ShippingAddress { get; set; }
    public string? BillingAddress { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<PurchaseOrderItemDetailDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class PurchaseOrderItemDetailDto
{
    public Guid Id { get; set; }
    public int LineNumber { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public int Quantity { get; set; }
    public int ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
}

public class PurchaseOrderStatisticsDto
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int ReceivedOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalPurchases { get; set; }
    public decimal PendingAmount { get; set; }
    public decimal AverageOrderValue { get; set; }
    public List<ChartDataDto> OrdersByMonth { get; set; } = new();
    public List<ChartDataDto> PurchasesByMonth { get; set; } = new();
    public List<ChartDataDto> OrdersByStatus { get; set; } = new();
}
