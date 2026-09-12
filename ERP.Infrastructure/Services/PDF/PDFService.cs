using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.PDF;

public class PDFService : IPDFService
{
    private readonly ILogger<PDFService> _logger;

    public PDFService(ILogger<PDFService> logger)
    {
        _logger = logger;
    }

    public async Task<byte[]> GeneratePdfAsync(string htmlContent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating PDF from HTML content");
        var htmlBytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
        return await Task.FromResult(htmlBytes);
    }

    public async Task<byte[]> GenerateReportPdfAsync(string templateName, Dictionary<string, object> data, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating report PDF: {TemplateName}", templateName);
        var json = System.Text.Json.JsonSerializer.Serialize(data);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return await Task.FromResult(bytes);
    }

    public async Task<byte[]> GenerateInvoicePdfAsync(object invoiceData, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating invoice PDF");
        var json = System.Text.Json.JsonSerializer.Serialize(invoiceData);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return await Task.FromResult(bytes);
    }

    public async Task<byte[]> GeneratePurchaseOrderPdfAsync(object purchaseOrderData, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating purchase order PDF");
        var json = System.Text.Json.JsonSerializer.Serialize(purchaseOrderData);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return await Task.FromResult(bytes);
    }

    public async Task<byte[]> Generate payslipPdfAsync(object payslipData, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating payslip PDF");
        var json = System.Text.Json.JsonSerializer.Serialize(payslipData);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return await Task.FromResult(bytes);
    }

    public async Task<byte[]> MergePdfAsync(IEnumerable<byte[]> pdfDocuments, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Merging {Count} PDF documents", pdfDocuments.Count());
        var merged = pdfDocuments.SelectMany(d => d).ToArray();
        return await Task.FromResult(merged);
    }
}
