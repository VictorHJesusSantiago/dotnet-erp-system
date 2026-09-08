using ERP.Application.DTOs.Sales;
using MediatR;

namespace ERP.Application.Features.Sales.Orders.Queries;

public record GetSalesOrdersQuery(
    string? SearchTerm = null,
    Guid? CustomerId = null,
    string? Status = null,
    string? PaymentStatus = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<SalesOrderListDto>>;

public record GetSalesOrderByIdQuery(Guid Id) : IRequest<SalesOrderDetailDto>;

public record GetSalesOrderByNumberQuery(string OrderNumber) : IRequest<SalesOrderDetailDto>;

public record GetOrderStatisticsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null
) : IRequest<OrderStatisticsDto>;

public record ExportSalesOrdersQuery(
    string Format,
    List<string>? Columns = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null
) : IRequest<byte[]>;

public class SalesOrderDetailDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? ShippingAddress { get; set; }
    public string? BillingAddress { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<SalesOrderItemDetailDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class SalesOrderItemDetailDto
{
    public Guid Id { get; set; }
    public int LineNumber { get; set; }
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public int Quantity { get; set; }
    public int ShippedQuantity { get; set; }
    public int DeliveredQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
}

public class OrderStatisticsDto
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int ShippedOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal PendingRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal LargestOrder { get; set; }
    public List<ChartDataDto> OrdersByMonth { get; set; } = new();
    public List<ChartDataDto> RevenueByMonth { get; set; } = new();
    public List<ChartDataDto> OrdersByStatus { get; set; } = new();
}
