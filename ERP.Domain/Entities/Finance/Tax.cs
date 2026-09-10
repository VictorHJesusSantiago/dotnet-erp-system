using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Tax : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaxType Type { get; set; }
    public decimal Rate { get; set; }
    public bool IsCompound { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public Guid? AccountId { get; set; }
    public Account? Account { get; set; }
    public string? TaxCode { get; set; }
    public decimal? MaxAmount { get; set; }
    public decimal? MinAmount { get; set; }
    public ICollection<TaxTransaction> Transactions { get; set; } = new List<TaxTransaction>();
}

public enum TaxType
{
    SalesTax,
    PurchaseTax,
    VAT,
    GST,
    WithholdingTax,
    ExciseTax,
    PropertyTax
}
