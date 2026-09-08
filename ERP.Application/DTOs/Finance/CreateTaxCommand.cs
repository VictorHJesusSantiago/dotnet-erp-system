using ERP.Domain.Entities.Finance;
using MediatR;

namespace ERP.Application.DTOs.Finance;

public class CreateTaxCommand : IRequest<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaxType Type { get; set; }
    public decimal Rate { get; set; }
    public bool IsCompound { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public Guid? AccountId { get; set; }
}
