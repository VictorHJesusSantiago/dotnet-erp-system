namespace ERP.Infrastructure.Services.Export;

public interface IExportService
{
    Task<byte[]> ExportToCsvAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, CancellationToken cancellationToken = default);
    Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, string sheetName = "Sheet1", CancellationToken cancellationToken = default);
    Task<byte[]> ExportToPdfAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, string title, CancellationToken cancellationToken = default);
    Task<byte[]> ExportToXmlAsync<T>(IEnumerable<T> data, string rootElement, CancellationToken cancellationToken = default);
    Task<byte[]> ExportToJsonAsync<T>(IEnumerable<T> data, CancellationToken cancellationToken = default);
}
