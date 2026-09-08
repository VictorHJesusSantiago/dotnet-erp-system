using MediatR;

namespace ERP.Application.DTOs.SupplyChain;

public class ReceiveGoodsCommand : IRequest<Guid>
{
    public Guid PurchaseOrderId { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid? WarehouseId { get; set; }
    public string ReceivedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public List<ReceiveGoodsItemDto> Items { get; set; } = new();
}

public class ReceiveGoodsItemDto
{
    public Guid PurchaseOrderItemId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public string? RejectionReason { get; set; }
    public string? BatchNumber { get; set; }
}
