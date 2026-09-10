using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Budget : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public BudgetStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public Guid? DepartmentId { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Notes { get; set; }
    public ICollection<BudgetLine> Lines { get; set; } = new List<BudgetLine>();
}

public enum BudgetStatus
{
    Draft,
    Submitted,
    Approved,
    Active,
    Closed,
    Rejected
}
