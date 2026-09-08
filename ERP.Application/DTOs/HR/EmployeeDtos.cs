namespace ERP.Application.DTOs.HR;

public class EmployeeListDto
{
    public Guid Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public string? Manager { get; set; }
    public DateTime HireDate { get; set; }
    public string EmploymentStatus { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
}

public class EmployeeDetailDto
{
    public Guid Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? MobilePhone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? TaxId { get; set; }
    public string? SocialSecurityNumber { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? Department { get; set; }
    public Guid? PositionId { get; set; }
    public string? Position { get; set; }
    public Guid? ManagerId { get; set; }
    public string? Manager { get; set; }
    public Guid? BranchId { get; set; }
    public string? Branch { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public string EmploymentStatus { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public decimal? BaseSalary { get; set; }
    public string? SalaryCurrency { get; set; }
    public string? PayFrequency { get; set; }
    public AddressDto? HomeAddress { get; set; }
    public EmergencyContactDto? EmergencyContact { get; set; }
    public List<EmployeeBenefitDto> Benefits { get; set; } = new();
    public List<EmployeeDocumentDto> Documents { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}

public class AddressDto
{
    public string? Street1 { get; set; }
    public string? Street2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
}

public class EmergencyContactDto
{
    public string Name { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class EmployeeBenefitDto
{
    public Guid Id { get; set; }
    public string BenefitType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Frequency { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
}

public class EmployeeDocumentDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string? Url { get; set; }
    public DateTime UploadedAt { get; set; }
    public string? UploadedBy { get; set; }
}

public class DepartmentListDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public string? ParentDepartment { get; set; }
    public Guid? ManagerId { get; set; }
    public string? Manager { get; set; }
    public int EmployeeCount { get; set; }
    public bool IsActive { get; set; }
}

public class DepartmentDetailDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public string? ParentDepartment { get; set; }
    public Guid? ManagerId { get; set; }
    public string? Manager { get; set; }
    public string? CostCenter { get; set; }
    public int EmployeeCount { get; set; }
    public bool IsActive { get; set; }
    public List<DepartmentListDto> SubDepartments { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class PositionDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DepartmentId { get; set; }
    public string? Department { get; set; }
    public string? Level { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public int CurrentHeadcount { get; set; }
    public int? MaxHeadcount { get; set; }
    public bool IsActive { get; set; }
}

public class AttendanceDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public TimeSpan? TotalHours { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsOvertime { get; set; }
    public decimal? OvertimeHours { get; set; }
}

public class LeaveDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
}

public class PayrollDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal SocialSecurityDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? PaidDate { get; set; }
    public string? PaymentMethod { get; set; }
}

public class PerformanceReviewDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
    public string ReviewPeriod { get; set; } = string.Empty;
    public decimal OverallScore { get; set; }
    public string? Comments { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<PerformanceMetricDto> Metrics { get; set; } = new();
}

public class PerformanceMetricDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string MetricName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public decimal Weight { get; set; }
    public string? Comments { get; set; }
}

public class TrainingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TrainingType { get; set; } = string.Empty;
    public string? Trainer { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxParticipants { get; set; }
    public int EnrolledCount { get; set; }
    public decimal? Cost { get; set; }
    public string? Location { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
}

public class EmployeeSummaryDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int NewHiresThisMonth { get; set; }
    public int TerminationsThisMonth { get; set; }
    public int OnLeaveToday { get; set; }
    public List<ChartDataDto> DepartmentDistribution { get; set; } = new();
    public List<ChartDataDto> EmploymentTypeDistribution { get; set; } = new();
}
