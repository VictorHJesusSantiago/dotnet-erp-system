using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Reporting;

public class ReportingService : IReportingService
{
    private readonly ILogger<ReportingService> _logger;

    public ReportingService(ILogger<ReportingService> logger)
    {
        _logger = logger;
    }

    public async Task<byte[]> GenerateReportAsync(string reportType, Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating report: {ReportType}", reportType);
        var json = System.Text.Json.JsonSerializer.Serialize(parameters);
        return await Task.FromResult(Encoding.UTF8.GetBytes(json));
    }

    public async Task<string> ScheduleReportAsync(string reportType, Dictionary<string, object> parameters, DateTime scheduledAt, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Scheduling report: {ReportType} at {ScheduledAt}", reportType, scheduledAt);
        await Task.CompletedTask;
        return Guid.NewGuid().ToString();
    }

    public async Task CancelScheduledReportAsync(string scheduleId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cancelling scheduled report: {ScheduleId}", scheduleId);
        await Task.CompletedTask;
    }

    public async Task<IReadOnlyList<string>> GetAvailableReportTypesAsync(CancellationToken cancellationToken = default)
    {
        var types = new List<string>
        {
            "SalesReport", "PurchaseReport", "InventoryReport",
            "FinancialReport", "HRReport", "PayrollReport",
            "ProjectReport", "TaxReport", "BudgetReport"
        };
        return await Task.FromResult(types.AsReadOnly());
    }

    private static class Encoding
    {
        public static byte[] GetBytes(string s) => System.Text.Encoding.UTF8.GetBytes(s);
    }
}
