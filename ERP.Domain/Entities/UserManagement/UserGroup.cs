using ERP.Domain.Common;

namespace ERP.Domain.Entities.UserManagement;

public class UserGroup : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? ParentGroupId { get; set; }
    public string? ManagerId { get; set; }
    public ICollection<UserGroupMember> Members { get; set; } = new List<UserGroupMember>();
}
