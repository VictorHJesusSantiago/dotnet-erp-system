using ERP.Domain.Common;

namespace ERP.Domain.Entities.Settings;

public class Branch : BaseEntity, IAuditableEntity
{
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ManagerId { get; set; }
    public string? ParentBranchId { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? TaxId { get; set; }
}
