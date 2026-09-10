using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class TaxTransaction : BaseEntity
{
    public Guid TaxId { get; set; }
    public Tax Tax { get; set; } = null!;
    public string TransactionType { get; set; } = string.Empty;
    public Guid? JournalEntryId { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
