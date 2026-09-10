using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class DashboardShare : BaseEntity
{
    public Guid DashboardId { get; set; }
    public Dashboard Dashboard { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public DateTime SharedDate { get; set; }
    public string? SharedBy { get; set; }
}
