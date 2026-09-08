using MediatR;

namespace ERP.Application.DTOs.Sales;

public class CreateQuotationCommand : IRequest<Guid>
{
    public Guid CustomerId { get; set; }
    public DateTime QuotationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentTerms { get; set; } = string.Empty;
    public string ValidityPeriod { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string TermsAndConditions { get; set; } = string.Empty;
    public List<SalesOrderItemDto> Items { get; set; } = new();
}
