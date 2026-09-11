using ERP.Domain.Common;

namespace ERP.Domain.Entities.UserManagement;

public class ApplicationUserRole : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public string? AssignedBy { get; set; }
    public bool IsActive { get; set; } = true;
}
