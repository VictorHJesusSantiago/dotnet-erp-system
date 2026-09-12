using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Print;

public class PrintService : IPrintService
{
    private readonly ILogger<PrintService> _logger;

    public PrintService(ILogger<PrintService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> PrintAsync(byte[] document, string printerName, int copies = 1, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Printing document to {PrinterName}, {Copies} copies", printerName, copies);
        await Task.CompletedTask;
        return true;
    }

    public async Task<IReadOnlyList<string>> GetAvailablePrintersAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult<IReadOnlyList<string>>(new List<string> { "Default", "Printer1", "Printer2" });
    }

    public async Task<string> GeneratePrintJobAsync(byte[] document, string printerName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating print job for {PrinterName}", printerName);
        await Task.CompletedTask;
        return Guid.NewGuid().ToString();
    }

    public async Task<PrintJobStatus> GetPrintJobStatusAsync(string jobId, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(new PrintJobStatus
        {
            JobId = jobId,
            Status = "Completed",
            Pages = 1
        });
    }

    public async Task CancelPrintJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cancelling print job {JobId}", jobId);
        await Task.CompletedTask;
    }
}

public class PrintJobStatus
{
    public string JobId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Pages { get; set; }
}
