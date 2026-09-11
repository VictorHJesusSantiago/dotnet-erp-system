using ERP.Domain.Entities.SupplyChain;

namespace ERP.Domain.Interfaces;

public interface ISupplierRepository : IRepository<Supplier>
{
    Task<Supplier?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Supplier>> GetActiveSuppliersAsync();
    Task<IReadOnlyList<Supplier>> SearchByNameAsync(string name);
    Task<Supplier?> GetWithProductsAsync(Guid id);
}
