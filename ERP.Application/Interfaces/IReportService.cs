using ERP.Domain.Entities.Reporting;

namespace ERP.Application.Interfaces;

public interface IReportService
{
    Task<Report?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Report>> GetAllAsync();
    Task<Report> CreateAsync(Report report);
    Task UpdateAsync(Report report);
    Task DeleteAsync(Guid id);
    Task<Report?> GetByCodeAsync(string code);
    Task<string> GenerateReportAsync(Guid reportId, Dictionary<string, string> parameters);
}
