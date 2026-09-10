using ERP.Domain.Common;

namespace ERP.Domain.Entities.Finance;

public class Currency : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public bool IsBaseCurrency { get; set; }
    public bool IsActive { get; set; } = true;
    public int DecimalPlaces { get; set; } = 2;
    public string ThousandSeparator { get; set; } = ",";
    public string DecimalSeparator { get; set; } = ".";
    public DateTime LastUpdated { get; set; }
}
