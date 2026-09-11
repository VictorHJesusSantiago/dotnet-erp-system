using ERP.Domain.Entities.HR;

namespace ERP.Domain.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId);
    Task<IReadOnlyList<Employee>> GetByManagerAsync(Guid managerId);
    Task<Employee?> GetByEmployeeCodeAsync(string employeeCode);
    Task<Employee?> GetByEmailAsync(string email);
    Task<IReadOnlyList<Employee>> GetActiveEmployeesAsync();
}
