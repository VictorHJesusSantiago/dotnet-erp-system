using ERP.Application.Interfaces;
using ERP.Domain.Entities.HR;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    public EmployeeService(IEmployeeRepository employeeRepository) => _employeeRepository = employeeRepository;
    public async Task<Employee?> GetByIdAsync(Guid id) => await _employeeRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Employee>> GetAllAsync() => await _employeeRepository.GetAllAsync();
    public async Task<Employee> CreateAsync(Employee employee)
    {
        var existing = await _employeeRepository.GetByEmployeeCodeAsync(employee.EmployeeCode);
        if (existing != null) throw new EmployeeAlreadyExistsException(employee.EmployeeCode);
        return await _employeeRepository.AddAsync(employee);
    }
    public async Task UpdateAsync(Employee employee) => await _employeeRepository.UpdateAsync(employee);
    public async Task DeleteAsync(Guid id) => await _employeeRepository.DeleteAsync(id);
    public async Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId) =>
        await _employeeRepository.GetByDepartmentAsync(departmentId);
    public async Task<Employee?> GetByEmployeeCodeAsync(string employeeCode) =>
        await _employeeRepository.GetByEmployeeCodeAsync(employeeCode);
}
