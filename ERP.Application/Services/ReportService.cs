using ERP.Application.Interfaces;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;
    public ReportService(IReportRepository reportRepository) => _reportRepository = reportRepository;
    public async Task<Report?> GetByIdAsync(Guid id) => await _reportRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Report>> GetAllAsync() => await _reportRepository.GetAllAsync();
    public async Task<Report> CreateAsync(Report report) => await _reportRepository.AddAsync(report);
    public async Task UpdateAsync(Report report) => await _reportRepository.UpdateAsync(report);
    public async Task DeleteAsync(Guid id) => await _reportRepository.DeleteAsync(id);
    public async Task<Report?> GetByCodeAsync(string code) => await _reportRepository.GetByCodeAsync(code);
    public async Task<string> GenerateReportAsync(Guid reportId, Dictionary<string, string> parameters)
    {
        var report = await _reportRepository.GetByIdAsync(reportId);
        if (report == null) throw new Exception("Report not found.");
        report.LastRunDate = DateTime.UtcNow;
        report.RunCount++;
        await _reportRepository.UpdateAsync(report);
        return "Report generated successfully.";
    }
}
