using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class JournalEntryLine : BaseEntity
{
    public Guid JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;
    public int LineNumber { get; set; }
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? CostCenter { get; set; }
    public string? ProjectCode { get; set; }
    public string? TaxCode { get; set; }
    public decimal TaxAmount { get; set; }
    public Guid? CurrencyId { get; set; }
    public decimal? ForeignAmount { get; set; }
    public decimal? ExchangeRate { get; set; }
}
