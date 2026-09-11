using ERP.Domain.Entities.HR;

namespace ERP.Domain.Interfaces;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Department>> GetActiveDepartmentsAsync();
    Task<IReadOnlyList<Department>> GetWithEmployeesAsync();
}
