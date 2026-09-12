namespace ERP.Infrastructure.Services.PDF;

public interface IPDFService
{
    Task<byte[]> GeneratePdfAsync(string htmlContent, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateReportPdfAsync(string templateName, Dictionary<string, object> data, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateInvoicePdfAsync(object invoiceData, CancellationToken cancellationToken = default);
    Task<byte[]> GeneratePurchaseOrderPdfAsync(object purchaseOrderData, CancellationToken cancellationToken = default);
    Task<byte[]> MergePdfAsync(IEnumerable<byte[]> pdfDocuments, CancellationToken cancellationToken = default);
}
