using MediatR;

namespace ERP.Application.Features.Finance.Assets.Commands;

public record CreateAssetCommand(
    string AssetCode,
    string Name,
    string? Description,
    string AssetCategory,
    DateTime PurchaseDate,
    decimal PurchasePrice,
    decimal DepreciationRate,
    string DepreciationMethod,
    decimal SalvageValue,
    int UsefulLifeMonths,
    string? Location,
    Guid? DepartmentId
) : IRequest<Guid>;

public record UpdateAssetCommand(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    Guid? DepartmentId
) : IRequest<Unit>;

public record DeleteAssetCommand(Guid Id) : IRequest<Unit>;

public record DisposeAssetCommand(Guid Id, DateTime DisposalDate, decimal? DisposalAmount, string Reason) : IRequest<Unit>;

public record SellAssetCommand(Guid Id, DateTime SaleDate, decimal SaleAmount, string? Buyer) : IRequest<Unit>;

public record TransferAssetCommand(Guid Id, Guid NewDepartmentId, string? NewLocation, string? Reason) : IRequest<Unit>;

public record RunDepreciationCommand(DateTime DepreciationDate) : IRequest<DepreciationRunResult>;

public class DepreciationRunResult
{
    public int AssetsProcessed { get; set; }
    public decimal TotalDepreciation { get; set; }
    public List<AssetDepreciationDetailDto> Details { get; set; } = new();
}

public class AssetDepreciationDetailDto
{
    public Guid AssetId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public decimal PreviousValue { get; set; }
    public decimal DepreciationAmount { get; set; }
    public decimal NewValue { get; set; }
}
