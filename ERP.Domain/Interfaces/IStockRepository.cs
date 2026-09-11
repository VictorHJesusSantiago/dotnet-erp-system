using ERP.Domain.Entities.Inventory;

namespace ERP.Domain.Interfaces;

public interface IStockRepository : IRepository<Stock>
{
    Task<Stock?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId);
    Task<IReadOnlyList<Stock>> GetByWarehouseAsync(Guid warehouseId);
    Task<IReadOnlyList<Stock>> GetByProductAsync(Guid productId);
    Task<IReadOnlyList<Stock>> GetLowStockItemsAsync();
    Task<decimal> GetTotalStockValueAsync(Guid warehouseId);
}
