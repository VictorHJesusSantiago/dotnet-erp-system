using ERP.Domain.Common;

namespace ERP.Domain.Entities.Manufacturing;

public class ProductionLine : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal MaxCapacity { get; set; }
    public decimal CurrentCapacity { get; set; }
    public ProductionLineStatus Status { get; set; }
    public string? SupervisorId { get; set; }
    public DateTime? CommissionedDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<WorkCenter> WorkCenters { get; set; } = new List<WorkCenter>();
}

public enum ProductionLineStatus
{
    Active,
    Inactive,
    UnderMaintenance,
    Decommissioned
}
