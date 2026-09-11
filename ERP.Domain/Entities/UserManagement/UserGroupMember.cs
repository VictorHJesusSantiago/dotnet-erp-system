using ERP.Domain.Common;

namespace ERP.Domain.Entities.UserManagement;

public class UserGroupMember : BaseEntity
{
    public Guid GroupId { get; set; }
    public UserGroup Group { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public DateTime JoinedDate { get; set; }
    public string? AddedBy { get; set; }
    public bool IsActive { get; set; } = true;
    public string Role { get; set; } = string.Empty;
}
