using ERP.Domain.Entities.Inventory;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class WarehouseRepository : Repository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Warehouse?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(w => w.Code == code);
    public async Task<Warehouse?> GetDefaultWarehouseAsync() =>
        await _dbSet.FirstOrDefaultAsync(w => w.IsDefault);
    public async Task<IReadOnlyList<Warehouse>> GetActiveWarehousesAsync() =>
        await _dbSet.Where(w => w.Status == WarehouseStatus.Active).ToListAsync();
}
