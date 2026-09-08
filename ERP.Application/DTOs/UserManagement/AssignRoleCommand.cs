using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class AssignRoleCommand : IRequest<Unit>
{
    public string UserId { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
}
