using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreateAttendanceCommand : IRequest<Guid>
{
    public Guid EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan ClockInTime { get; set; }
    public TimeSpan? ClockOutTime { get; set; }
    public string Notes { get; set; } = string.Empty;
}
