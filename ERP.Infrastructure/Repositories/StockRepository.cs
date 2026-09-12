using ERP.Domain.Entities.Inventory;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class StockRepository : Repository<Stock>, IStockRepository
{
    public StockRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Stock?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId) =>
        await _dbSet.FirstOrDefaultAsync(s => s.ProductId == productId && s.WarehouseId == warehouseId);
    public async Task<IReadOnlyList<Stock>> GetByWarehouseAsync(Guid warehouseId) =>
        await _dbSet.Where(s => s.WarehouseId == warehouseId).Include(s => s.Product).ToListAsync();
    public async Task<IReadOnlyList<Stock>> GetByProductAsync(Guid productId) =>
        await _dbSet.Where(s => s.ProductId == productId).Include(s => s.Warehouse).ToListAsync();
    public async Task<IReadOnlyList<Stock>> GetLowStockItemsAsync() =>
        await _dbSet.Where(s => s.QuantityOnHand <= 0).ToListAsync();
    public async Task<decimal> GetTotalStockValueAsync(Guid warehouseId) =>
        await _dbSet.Where(s => s.WarehouseId == warehouseId).SumAsync(s => s.QuantityOnHand * s.UnitCost);
}
