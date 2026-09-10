using ERP.Domain.Common;

namespace ERP.Domain.Entities.Sales;

public class Commission : BaseEntity, IAuditableEntity
{
    public Guid SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    public string SalesRepId { get; set; } = string.Empty;
    public decimal SalesAmount { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal CommissionAmount { get; set; }
    public CommissionStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime? PaidDate { get; set; }
    public string? PaymentReference { get; set; }
    public string Period { get; set; } = string.Empty;
}

public enum CommissionStatus
{
    Pending,
    Approved,
    Paid,
    Cancelled
}
