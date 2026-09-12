using ERP.Domain.Entities.Integration;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class ExternalSystemRepository : Repository<ExternalSystem>, IExternalSystemRepository
{
    public ExternalSystemRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<ExternalSystem>> GetActiveSystemsAsync() =>
        await _dbSet.Where(e => e.IsActive).ToListAsync();
    public async Task<ExternalSystem?> GetByNameAsync(string name) =>
        await _dbSet.FirstOrDefaultAsync(e => e.Name == name);
    public async Task<IReadOnlyList<ExternalSystem>> GetByTypeAsync(ExternalSystemType type) =>
        await _dbSet.Where(e => e.Type == type).ToListAsync();
}
