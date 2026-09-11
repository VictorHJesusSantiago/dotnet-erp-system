using ERP.Domain.Common;

namespace ERP.Domain.Entities.UserManagement;

public class AuditTrail : BaseEntity
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; }
    public AuditActionType ActionType { get; set; }
    public string? AdditionalData { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}

public enum AuditActionType
{
    Create,
    Update,
    Delete,
    Login,
    Logout,
    View,
    Export,
    Import,
    Approve,
    Reject
}
