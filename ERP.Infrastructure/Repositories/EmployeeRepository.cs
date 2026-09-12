using ERP.Domain.Entities.HR;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId) =>
        await _dbSet.Where(e => e.DepartmentId == departmentId).ToListAsync();
    public async Task<IReadOnlyList<Employee>> GetByManagerAsync(Guid managerId) =>
        await _dbSet.Where(e => e.ManagerId == managerId).ToListAsync();
    public async Task<Employee?> GetByEmployeeCodeAsync(string employeeCode) =>
        await _dbSet.FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode);
    public async Task<Employee?> GetByEmailAsync(string email) =>
        await _dbSet.FirstOrDefaultAsync(e => e.Email == email);
    public async Task<IReadOnlyList<Employee>> GetActiveEmployeesAsync() =>
        await _dbSet.Where(e => e.Status == EmployeeStatus.Active).ToListAsync();
}
