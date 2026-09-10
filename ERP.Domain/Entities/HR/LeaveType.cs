using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class LeaveType : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DefaultDays { get; set; }
    public bool IsPaid { get; set; }
    public bool IsCarryForward { get; set; }
    public int MaxCarryForwardDays { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; } = true;
    public string ColorCode { get; set; } = string.Empty;
    public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
}
