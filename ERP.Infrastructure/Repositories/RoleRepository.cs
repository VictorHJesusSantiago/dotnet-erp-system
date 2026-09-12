using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Role?> GetByNameAsync(string name) =>
        await _dbSet.FirstOrDefaultAsync(r => r.Name == name);
    public async Task<IReadOnlyList<Role>> GetActiveRolesAsync() =>
        await _dbSet.Where(r => r.IsActive).ToListAsync();
    public async Task<Role?> GetWithPermissionsAsync(Guid id) =>
        await _dbSet.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(r => r.Id == id);
}
