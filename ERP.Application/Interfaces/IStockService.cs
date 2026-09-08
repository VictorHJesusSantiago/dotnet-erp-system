using ERP.Domain.Entities.Inventory;

namespace ERP.Application.Interfaces;

public interface IStockService
{
    Task<Stock?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Stock>> GetByWarehouseAsync(Guid warehouseId);
    Task<Stock?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId);
    Task ReceiveStockAsync(Guid productId, Guid warehouseId, decimal quantity, decimal unitCost);
    Task IssueStockAsync(Guid productId, Guid warehouseId, decimal quantity);
    Task TransferStockAsync(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, decimal quantity);
    Task AdjustStockAsync(Guid productId, Guid warehouseId, decimal newQuantity, string reason);
}
