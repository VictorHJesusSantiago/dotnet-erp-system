namespace ERP.Application.DTOs.HR;

public class AttendanceDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? ClockInTime { get; set; }
    public TimeSpan? ClockOutTime { get; set; }
    public decimal HoursWorked { get; set; }
    public string Status { get; set; } = string.Empty;
}
