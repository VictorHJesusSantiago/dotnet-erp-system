using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Position : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }
    public string Level { get; set; } = string.Empty;
    public string JobFamily { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
