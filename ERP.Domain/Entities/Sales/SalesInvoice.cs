using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class SalesInvoice : BaseEntity, IAuditableEntity
{
    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue => Amount - PaidAmount;
    public SalesInvoiceStatus Status { get; set; }
}

public enum SalesInvoiceStatus
{
    Draft,
    Issued,
    PartiallyPaid,
    Paid,
    Cancelled
}
