using ERP.Domain.Entities.HR;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Department?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(d => d.Code == code);
    public async Task<IReadOnlyList<Department>> GetActiveDepartmentsAsync() =>
        await _dbSet.Where(d => d.IsActive).ToListAsync();
    public async Task<IReadOnlyList<Department>> GetWithEmployeesAsync() =>
        await _dbSet.Include(d => d.Employees).ToListAsync();
}
