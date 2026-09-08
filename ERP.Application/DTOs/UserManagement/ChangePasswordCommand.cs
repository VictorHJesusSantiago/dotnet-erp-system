using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class ChangePasswordCommand : IRequest<Unit>
{
    public string UserId { get; set; } = string.Empty;
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
