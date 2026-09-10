using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class EmployeeBenefit : BaseEntity, IAuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Guid BenefitTypeId { get; set; }
    public BenefitType BenefitType { get; set; } = null!;
    public decimal EmployeeContribution { get; set; }
    public decimal EmployerContribution { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? PolicyNumber { get; set; }
    public string? Provider { get; set; }
    public string? Notes { get; set; }
}
