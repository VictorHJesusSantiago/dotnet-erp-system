using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class TrainingEnrollment : BaseEntity, IAuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Guid TrainingId { get; set; }
    public Training Training { get; set; } = null!;
    public DateTime EnrolledDate { get; set; }
    public EnrollmentStatus Status { get; set; }
    public decimal? Score { get; set; }
    public bool Completed { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string? CertificateUrl { get; set; }
    public string? Feedback { get; set; }
    public int? Rating { get; set; }
}

public enum EnrollmentStatus
{
    Enrolled,
    InProgress,
    Completed,
    Failed,
    Cancelled
}
