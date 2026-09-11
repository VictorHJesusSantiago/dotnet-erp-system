namespace ERP.Domain.Enums;

public enum PurchaseOrderStatus
{
    Draft,
    Submitted,
    Approved,
    PartiallyReceived,
    Received,
    Completed,
    Cancelled,
    OnHold
}

public enum GoodsReceiptStatus
{
    Draft,
    Received,
    Inspected,
    Accepted,
    Rejected,
    PartiallyAccepted
}

public enum PurchaseInvoiceStatus
{
    Draft,
    PendingApproval,
    Approved,
    Paid,
    PartiallyPaid,
    Overdue,
    Cancelled
}

public enum SupplierStatus
{
    Active,
    Inactive,
    Blacklisted,
    PendingApproval
}

public enum QualityStatus
{
    Pending,
    Passed,
    Failed,
    Conditional,
    InProgress
}
