using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class DepreciationSchedule : BaseEntity
{
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public int Period { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public decimal OpeningValue { get; set; }
    public decimal DepreciationAmount { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal ClosingValue { get; set; }
    public bool IsPosted { get; set; }
    public Guid? JournalEntryId { get; set; }
}
