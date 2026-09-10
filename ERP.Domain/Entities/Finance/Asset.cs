using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Asset : BaseEntity, IAuditableEntity
{
    public string AssetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AssetCategory Category { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal SalvageValue { get; set; }
    public int UsefulLifeMonths { get; set; }
    public DepreciationMethod DepreciationMethod { get; set; }
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public string Location { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public AssetStatus Status { get; set; }
    public DateTime? DisposalDate { get; set; }
    public decimal? DisposalPrice { get; set; }
    public ICollection<DepreciationSchedule> DepreciationSchedules { get; set; } = new List<DepreciationSchedule>();
}

public enum AssetCategory
{
    Building,
    Machinery,
    Vehicle,
    Furniture,
    Computer,
    Software,
    Land,
    Other
}

public enum AssetStatus
{
    Active,
    FullyDepreciated,
    Disposed,
    UnderMaintenance,
    Retired
}

public enum DepreciationMethod
{
    StraightLine,
    DecliningBalance,
    SumOfYearsDigits,
    UnitsOfProduction
}
