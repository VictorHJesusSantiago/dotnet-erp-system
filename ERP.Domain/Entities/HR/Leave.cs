using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Leave : BaseEntity, IAuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Guid LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public string? AttachmentUrl { get; set; }
    public bool IsHalfDay { get; set; }
    public string? ContactDuringLeave { get; set; }
}

public enum LeaveStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled,
    Completed
}
