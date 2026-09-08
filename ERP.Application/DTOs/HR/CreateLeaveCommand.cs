using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreateLeaveCommand : IRequest<Guid>
{
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsHalfDay { get; set; }
}
