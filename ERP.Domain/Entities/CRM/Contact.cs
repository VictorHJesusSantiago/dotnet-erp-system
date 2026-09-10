using ERP.Domain.Common;

namespace ERP.Domain.Entities.CRM;

public class Contact : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? OwnerId { get; set; }
    public ContactStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime? LastContactDate { get; set; }
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

public enum ContactStatus
{
    Active,
    Inactive,
    Archived
}
