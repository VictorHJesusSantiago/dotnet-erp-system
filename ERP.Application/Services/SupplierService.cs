using ERP.Application.Interfaces;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    public SupplierService(ISupplierRepository supplierRepository) => _supplierRepository = supplierRepository;
    public async Task<Supplier?> GetByIdAsync(Guid id) => await _supplierRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Supplier>> GetAllAsync() => await _supplierRepository.GetAllAsync();
    public async Task<Supplier> CreateAsync(Supplier supplier) => await _supplierRepository.AddAsync(supplier);
    public async Task UpdateAsync(Supplier supplier) => await _supplierRepository.UpdateAsync(supplier);
    public async Task DeleteAsync(Guid id) => await _supplierRepository.DeleteAsync(id);
    public async Task<Supplier?> GetByCodeAsync(string code) => await _supplierRepository.GetByCodeAsync(code);
}
