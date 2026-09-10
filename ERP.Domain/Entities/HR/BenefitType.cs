using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class BenefitType : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BenefitCategory Category { get; set; }
    public bool IsEmployerPaid { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal MaxContribution { get; set; }
    public string? TaxTreatment { get; set; }
    public ICollection<EmployeeBenefit> EmployeeBenefits { get; set; } = new List<EmployeeBenefit>();
}

public enum BenefitCategory
{
    Health,
    Dental,
    Vision,
    Life,
    Disability,
    Retirement,
    Wellness,
    Other
}
