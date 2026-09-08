using ERP.Domain.Entities.SupplyChain;

namespace ERP.Application.Interfaces;

public interface ISupplierService
{
    Task<Supplier?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Supplier>> GetAllAsync();
    Task<Supplier> CreateAsync(Supplier supplier);
    Task UpdateAsync(Supplier supplier);
    Task DeleteAsync(Guid id);
    Task<Supplier?> GetByCodeAsync(string code);
}
