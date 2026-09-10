using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class ProjectExpense : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid? TaskId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime ExpenseDate { get; set; }
    public string IncurredBy { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public ExpenseStatus Status { get; set; }
    public bool IsBillable { get; set; }
    public bool IsInvoiced { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum ExpenseStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Reimbursed
}
