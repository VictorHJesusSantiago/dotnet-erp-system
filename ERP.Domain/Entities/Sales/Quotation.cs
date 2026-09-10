using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class Quotation : BaseEntity, IAuditableEntity
{
    public string QuotationNumber { get; set; } = string.Empty;
    public DateTime QuotationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public QuotationStatus Status { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentTerms { get; set; } = string.Empty;
    public string ValidityPeriod { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string TermsAndConditions { get; set; } = string.Empty;
    public string? PreparedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public ICollection<QuotationItem> Items { get; set; } = new List<QuotationItem>();
}

public enum QuotationStatus
{
    Draft,
    Sent,
    Accepted,
    Rejected,
    Expired,
    Converted
}
