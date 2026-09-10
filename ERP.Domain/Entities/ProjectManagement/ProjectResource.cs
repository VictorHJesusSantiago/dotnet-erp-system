using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class ProjectResource : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string ResourceId { get; set; } = string.Empty;
    public string ResourceName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public decimal AllocatedHours { get; set; }
    public decimal UsedHours { get; set; }
    public DateTime AllocationStartDate { get; set; }
    public DateTime? AllocationEndDate { get; set; }
    public ResourceAllocationStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum ResourceAllocationStatus
{
    Allocated,
    Active,
    Completed,
    Released
}
