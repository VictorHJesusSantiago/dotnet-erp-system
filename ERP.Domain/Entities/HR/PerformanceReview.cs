using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class PerformanceReview : BaseEntity, IAuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public string ReviewPeriod { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
    public Guid ReviewerId { get; set; }
    public Employee Reviewer { get; set; } = null!;
    public decimal OverallRating { get; set; }
    public string Strengths { get; set; } = string.Empty;
    public string AreasForImprovement { get; set; } = string.Empty;
    public string Goals { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string? EmployeeComments { get; set; }
    public DateTime? EmployeeAcknowledgedAt { get; set; }
    public ICollection<PerformanceMetric> Metrics { get; set; } = new List<PerformanceMetric>();
}

public enum ReviewStatus
{
    Draft,
    Submitted,
    UnderReview,
    Completed,
    Acknowledged
}
