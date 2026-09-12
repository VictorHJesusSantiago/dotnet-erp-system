using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class ReportRepository : Repository<Report>, IReportRepository
{
    public ReportRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Report?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(r => r.Code == code);
    public async Task<IReadOnlyList<Report>> GetByCategoryAsync(ReportCategory category) =>
        await _dbSet.Where(r => r.Category == category).ToListAsync();
    public async Task<IReadOnlyList<Report>> GetByModuleAsync(string module) =>
        await _dbSet.Where(r => r.Module == module).ToListAsync();
    public async Task<IReadOnlyList<Report>> GetPublicReportsAsync() =>
        await _dbSet.Where(r => r.IsPublic).ToListAsync();
}
