using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class SalesOrder : BaseEntity, IAuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? RequiredDate { get; set; }
    public DateTime? ShippedDate { get; set; }
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public Guid? QuotationId { get; set; }
    public SalesOrderStatus Status { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public string ShippingMethod { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue => TotalAmount - PaidAmount;
    public string Currency { get; set; } = "USD";
    public string Notes { get; set; } = string.Empty;
    public string? SalesRepresentative { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
    public ICollection<SalesInvoice> Invoices { get; set; } = new List<SalesInvoice>();
    public ICollection<SalesShipment> Shipments { get; set; } = new List<SalesShipment>();
}

public enum SalesOrderStatus
{
    Draft,
    Confirmed,
    Processing,
    PartiallyShipped,
    Shipped,
    Delivered,
    Invoiced,
    Completed,
    Cancelled
}
