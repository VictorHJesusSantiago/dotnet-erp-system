using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class SupplierRepository : Repository<Supplier>, ISupplierRepository
{
    public SupplierRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Supplier?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(s => s.Code == code);
    public async Task<IReadOnlyList<Supplier>> GetActiveSuppliersAsync() =>
        await _dbSet.Where(s => s.Status == SupplierStatus.Active).ToListAsync();
    public async Task<IReadOnlyList<Supplier>> SearchByNameAsync(string name) =>
        await _dbSet.Where(s => s.Name.Contains(name)).ToListAsync();
    public async Task<Supplier?> GetWithProductsAsync(Guid id) =>
        await _dbSet.Include(s => s.SupplierProducts).FirstOrDefaultAsync(s => s.Id == id);
}
