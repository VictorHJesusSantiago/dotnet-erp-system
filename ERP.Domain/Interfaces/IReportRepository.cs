using ERP.Domain.Entities.Reporting;

namespace ERP.Domain.Interfaces;

public interface IReportRepository : IRepository<Report>
{
    Task<Report?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Report>> GetByCategoryAsync(ReportCategory category);
    Task<IReadOnlyList<Report>> GetByModuleAsync(string module);
    Task<IReadOnlyList<Report>> GetPublicReportsAsync();
}
