using ERP.Domain.Common;

namespace ERP.Domain.Entities.Settings;

public class FiscalYear : BaseEntity, IAuditableEntity
{
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsClosed { get; set; }
    public DateTime? ClosedDate { get; set; }
    public string? ClosedBy { get; set; }
    public ICollection<Period> Periods { get; set; } = new List<Period>();
}
