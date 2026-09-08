using ERP.Domain.Entities.HR;

namespace ERP.Application.Interfaces;

public interface IEmployeeService
{
    Task<Employee?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Employee>> GetAllAsync();
    Task<Employee> CreateAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(Guid id);
    Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId);
    Task<Employee?> GetByEmployeeCodeAsync(string employeeCode);
}
