using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Ledger : BaseEntity, IAuditableEntity
{
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateTime TransactionDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal Balance { get; set; }
    public Guid? JournalEntryId { get; set; }
    public JournalEntry? JournalEntry { get; set; }
    public string? Reference { get; set; }
    public string? TransactionType { get; set; }
    public string Currency { get; set; } = "USD";
}
