using ERP.Domain.Entities.Inventory;

namespace ERP.Domain.Interfaces;

public interface IWarehouseRepository : IRepository<Warehouse>
{
    Task<Warehouse?> GetByCodeAsync(string code);
    Task<Warehouse?> GetDefaultWarehouseAsync();
    Task<IReadOnlyList<Warehouse>> GetActiveWarehousesAsync();
}
