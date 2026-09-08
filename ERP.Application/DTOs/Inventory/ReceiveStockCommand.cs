using MediatR;

namespace ERP.Application.DTOs.Inventory;

public class ReceiveStockCommand : IRequest<Unit>
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public string? BatchNumber { get; set; }
    public string? Notes { get; set; }
}
