using ERP.Domain.Entities.Finance;
using MediatR;

namespace ERP.Application.DTOs.Finance;

public class CreateAssetCommand : IRequest<Guid>
{
    public string AssetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AssetCategory Category { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalvageValue { get; set; }
    public int UsefulLifeMonths { get; set; }
    public DepreciationMethod DepreciationMethod { get; set; }
    public Guid AccountId { get; set; }
    public string Location { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
}
