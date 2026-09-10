using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class TimeEntry : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public Guid? TaskId { get; set; }
    public Task? Task { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public decimal? HourlyRate { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsBillable { get; set; } = true;
    public bool IsInvoiced { get; set; }
    public TimeEntryStatus Status { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Category { get; set; }
}

public enum TimeEntryStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected
}
