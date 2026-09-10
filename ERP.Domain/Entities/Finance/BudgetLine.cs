using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class BudgetLine : BaseEntity
{
    public Guid BudgetId { get; set; }
    public Budget Budget { get; set; } = null!;
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal Variance => BudgetAmount - ActualAmount;
    public decimal VariancePercentage => BudgetAmount != 0 ? (Variance / BudgetAmount) * 100 : 0;
    public string? Notes { get; set; }
    public string? Period { get; set; }
}
