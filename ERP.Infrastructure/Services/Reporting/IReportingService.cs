namespace ERP.Infrastructure.Services.Reporting;

public interface IReportingService
{
    Task<byte[]> GenerateReportAsync(string reportType, Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
    Task<string> ScheduleReportAsync(string reportType, Dictionary<string, object> parameters, DateTime scheduledAt, CancellationToken cancellationToken = default);
    Task CancelScheduledReportAsync(string scheduleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetAvailableReportTypesAsync(CancellationToken cancellationToken = default);
}
