using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Account : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountSubType SubType { get; set; }
    public Guid? ParentAccountId { get; set; }
    public Account? ParentAccount { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal Balance { get; set; }
    public decimal OpeningBalance { get; set; }
    public bool IsActive { get; set; } = true;
    public bool AllowManualEntry { get; set; }
    public int Level { get; set; }
    public string? TaxCode { get; set; }
    public ICollection<Account> ChildAccounts { get; set; } = new List<Account>();
    public ICollection<JournalEntryLine> JournalEntryLines { get; set; } = new List<JournalEntryLine>();
    public ICollection<BudgetLine> BudgetLines { get; set; } = new List<BudgetLine>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}

public enum AccountType
{
    Asset,
    Liability,
    Equity,
    Revenue,
    Expense
}

public enum AccountSubType
{
    CurrentAsset,
    FixedAsset,
    OtherAsset,
    CurrentLiability,
    LongTermLiability,
    Equity,
    Revenue,
    CostOfGoodsSold,
    OperatingExpense,
    OtherIncome,
    OtherExpense
}
