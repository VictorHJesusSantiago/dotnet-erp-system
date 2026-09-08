using MediatR;

namespace ERP.Application.Features.Finance.Assets.Queries;

public record GetAssetsQuery(
    string? SearchTerm = null,
    string? Category = null,
    string? Status = null,
    Guid? DepartmentId = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<AssetDto>>;

public record GetAssetByIdQuery(Guid Id) : IRequest<AssetDto>;

public record GetAssetByCodeQuery(string Code) : IRequest<AssetDto>;

public record GetAssetDepreciationScheduleQuery(Guid AssetId) : IRequest<DepreciationScheduleDto>;

public record GetAssetRegisterQuery(
    string? Category = null,
    DateTime? AsOfDate = null
) : IRequest<AssetRegisterDto>;

public record ExportAssetsQuery(string Format, List<string>? Columns = null, string? Category = null) : IRequest<byte[]>;

public class DepreciationScheduleDto
{
    public Guid AssetId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SalvageValue { get; set; }
    public int UsefulLifeMonths { get; set; }
    public decimal MonthlyDepreciation { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal CurrentValue { get; set; }
    public List<DepreciationEntryDto> Entries { get; set; } = new();
}

public class DepreciationEntryDto
{
    public DateTime Date { get; set; }
    public decimal DepreciationAmount { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal BookValue { get; set; }
}

public class AssetRegisterDto
{
    public int TotalAssets { get; set; }
    public decimal TotalPurchaseValue { get; set; }
    public decimal TotalCurrentValue { get; set; }
    public decimal TotalAccumulatedDepreciation { get; set; }
    public List<AssetDto> Assets { get; set; } = new();
}
