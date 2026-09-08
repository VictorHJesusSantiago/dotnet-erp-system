using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class CreateUserCommand : IRequest<Guid>
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public List<Guid> RoleIds { get; set; } = new();
}
