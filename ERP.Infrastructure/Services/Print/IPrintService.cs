namespace ERP.Infrastructure.Services.Print;

public interface IPrintService
{
    Task<bool> PrintAsync(byte[] document, string printerName, int copies = 1, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetAvailablePrintersAsync(CancellationToken cancellationToken = default);
    Task<string> GeneratePrintJobAsync(byte[] document, string printerName, CancellationToken cancellationToken = default);
    Task<PrintJobStatus> GetPrintJobStatusAsync(string jobId, CancellationToken cancellationToken = default);
    Task CancelPrintJobAsync(string jobId, CancellationToken cancellationToken = default);
}
