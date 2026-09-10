using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Employee : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public string MaritalStatus { get; set; } = string.Empty;
    public int NumberOfDependents { get; set; }
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string ProfilePictureUrl { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; }
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public Guid PositionId { get; set; }
    public Position Position { get; set; } = null!;
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public string? UserId { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    public ICollection<PayrollRecord> PayrollRecords { get; set; } = new List<PayrollRecord>();
    public ICollection<EmployeeBenefit> Benefits { get; set; } = new List<EmployeeBenefit>();
    public ICollection<TrainingEnrollment> TrainingEnrollments { get; set; } = new List<TrainingEnrollment>();
    public ICollection<PerformanceReview> PerformanceReviews { get; set; } = new List<PerformanceReview>();
    public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
    public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();
}

public enum EmployeeStatus
{
    Active,
    OnLeave,
    Terminated,
    Suspended,
    Probation,
    Resigned
}
