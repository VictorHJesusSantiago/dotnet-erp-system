using ERP.Domain.Common;

namespace ERP.Domain.Entities.UserManagement;

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
    public bool IsGranted { get; set; } = true;
    public DateTime? GrantedAt { get; set; }
    public string? GrantedBy { get; set; }
}
