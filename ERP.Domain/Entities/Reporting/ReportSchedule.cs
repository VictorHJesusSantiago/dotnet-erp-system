using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class ReportSchedule : BaseEntity, IAuditableEntity
{
    public Guid ReportId { get; set; }
    public Report Report { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public ScheduleFrequency Frequency { get; set; }
    public string CronExpression { get; set; } = string.Empty;
    public string? Recipients { get; set; }
    public string? Format { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? NextRunDate { get; set; }
    public DateTime? LastRunDate { get; set; }
    public string? Parameters { get; set; }
    public ScheduleStatus Status { get; set; }
}

public enum ScheduleFrequency
{
    Once,
    Daily,
    Weekly,
    Monthly,
    Quarterly,
    Yearly
}

public enum ScheduleStatus
{
    Active,
    Paused,
    Completed,
    Failed
}
