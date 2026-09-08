using MediatR;

namespace ERP.Application.DTOs.HR;

public class RejectLeaveCommand : IRequest<Unit>
{
    public Guid LeaveId { get; set; }
    public string RejectedBy { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
