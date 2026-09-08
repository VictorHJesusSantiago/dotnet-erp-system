using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Features.SupplyChain.PurchaseOrders.Commands;

public record CreatePurchaseOrderCommand(
    Guid SupplierId,
    DateTime OrderDate,
    DateTime? ExpectedDeliveryDate,
    string? ShippingAddress,
    string? BillingAddress,
    string? PaymentTerms,
    string? Notes,
    List<PurchaseOrderItemCommand> Items
) : IRequest<Guid>;

public record UpdatePurchaseOrderCommand(
    Guid Id,
    DateTime? ExpectedDeliveryDate,
    string? ShippingAddress,
    string? BillingAddress,
    string? Notes,
    List<PurchaseOrderItemCommand> Items
) : IRequest<Unit>;

public record DeletePurchaseOrderCommand(Guid Id) : IRequest<Unit>;

public record ApprovePurchaseOrderCommand(Guid Id, string? Comments) : IRequest<Unit>;

public record RejectPurchaseOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ReceivePurchaseOrderCommand(
    Guid Id,
    List<ReceiveItemCommand> Items,
    string? ReceivedBy,
    string? Notes
) : IRequest<Guid>;

public record CancelPurchaseOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ClosePurchaseOrderCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record ReopenPurchaseOrderCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ConvertToGoodsReceiptCommand(Guid Id) : IRequest<Guid>;

public class PurchaseOrderItemCommand
{
    public Guid ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public string? TaxCode { get; set; }
    public decimal TaxRate { get; set; }
    public string? Notes { get; set; }
}

public class ReceiveItemCommand
{
    public Guid OrderItemId { get; set; }
    public int Quantity { get; set; }
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? Notes { get; set; }
}
