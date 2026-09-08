using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class RevokeRoleCommand : IRequest<Unit>
{
    public string UserId { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
}
