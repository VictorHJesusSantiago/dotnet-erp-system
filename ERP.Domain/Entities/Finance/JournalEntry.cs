using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class JournalEntry : BaseEntity, IAuditableEntity
{
    public string EntryNumber { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public JournalEntryType Type { get; set; }
    public JournalEntryStatus Status { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal ExchangeRate { get; set; } = 1;
    public Guid? FiscalYearId { get; set; }
    public string? PostingReference { get; set; }
    public string? Notes { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ReversedBy { get; set; }
    public DateTime? ReversedAt { get; set; }
    public bool IsReversed { get; set; }
    public ICollection<JournalEntryLine> Lines { get; set; } = new List<JournalEntryLine>();
}

public enum JournalEntryType
{
    General,
    Sales,
    Purchase,
    Receipt,
    Payment,
    Adjustment,
    Recurring,
    Closing
}

public enum JournalEntryStatus
{
    Draft,
    PendingApproval,
    Approved,
    Posted,
    Rejected,
    Reversed
}
