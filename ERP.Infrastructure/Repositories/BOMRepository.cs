using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class BOMRepository : Repository<BillOfMaterial>, IBOMRepository
{
    public BOMRepository(ApplicationDbContext context) : base(context) { }
    public async Task<BillOfMaterial?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(b => b.Code == code);
    public async Task<IReadOnlyList<BillOfMaterial>> GetByProductAsync(string productCode) =>
        await _dbSet.Where(b => b.ProductCode == productCode).ToListAsync();
    public async Task<BillOfMaterial?> GetDefaultBOMAsync(string productCode) =>
        await _dbSet.FirstOrDefaultAsync(b => b.ProductCode == productCode && b.IsDefault);
}
