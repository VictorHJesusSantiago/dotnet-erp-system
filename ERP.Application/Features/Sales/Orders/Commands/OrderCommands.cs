using ERP.Application.DTOs.Sales;
using MediatR;

namespace ERP.Application.Features.Sales.Orders.Commands;

public record CreateSalesOrderCommand(
    string? CustomerId,
    DateTime OrderDate,
    DateTime? DeliveryDate,
    string? ShippingAddress,
    string? BillingAddress,
    string? Notes,
    List<SalesOrderItemDto> Items
) : IRequest<Guid>;

public record UpdateSalesOrderCommand(
    Guid Id,
    DateTime? DeliveryDate,
    string? ShippingAddress,
    string? BillingAddress,
    string? Notes,
    List<SalesOrderItemDto> Items
) : IRequest<Unit>;

public record DeleteSalesOrderCommand(Guid Id) : IRequest<Unit>;

public record ApproveSalesOrderCommand(Guid Id, string? Comments) : IRequest<Unit>;

public record RejectSalesOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ShipSalesOrderCommand(
    Guid Id,
    string? TrackingNumber,
    string? Carrier,
    string? Notes
) : IRequest<Unit>;

public record DeliverSalesOrderCommand(Guid Id, string? ReceivedBy, string? Notes) : IRequest<Unit>;

public record CompleteSalesOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record CancelSalesOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record HoldSalesOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ReleaseSalesOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record ReturnSalesOrderCommand(
    Guid Id,
    List<SalesOrderReturnItemDto> Items,
    string Reason,
    string? Notes
) : IRequest<Guid>;

public record CloneSalesOrderCommand(Guid Id) : IRequest<Guid>;

public record ConvertQuoteToOrderCommand(Guid QuoteId) : IRequest<Guid>;

public class SalesOrderItemDto
{
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public string? TaxCode { get; set; }
    public decimal TaxRate { get; set; }
    public string? Notes { get; set; }
}

public class SalesOrderReturnItemDto
{
    public Guid OrderItemId { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}
