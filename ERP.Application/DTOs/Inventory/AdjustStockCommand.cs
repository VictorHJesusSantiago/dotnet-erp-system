using MediatR;

namespace ERP.Application.DTOs.Inventory;

public class AdjustStockCommand : IRequest<Unit>
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal NewQuantity { get; set; }
    public string Reason { get; set; } = string.Empty;
}
