using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Training : BaseEntity, IAuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TrainingCategory Category { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Hours { get; set; }
    public decimal Cost { get; set; }
    public int MaxParticipants { get; set; }
    public TrainingStatus Status { get; set; }
    public string? MaterialsUrl { get; set; }
    public bool IsMandatory { get; set; }
    public ICollection<TrainingEnrollment> Enrollments { get; set; } = new List<TrainingEnrollment>();
}

public enum TrainingCategory
{
    Technical,
    SoftSkills,
    Compliance,
    Safety,
    Leadership,
    Onboarding,
    Other
}

public enum TrainingStatus
{
    Scheduled,
    InProgress,
    Completed,
    Cancelled
}
