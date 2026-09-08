using MediatR;

namespace ERP.Application.DTOs.HR;

public class ApproveLeaveCommand : IRequest<Unit>
{
    public Guid LeaveId { get; set; }
    public string ApprovedBy { get; set; } = string.Empty;
    public string? Comments { get; set; }
}
