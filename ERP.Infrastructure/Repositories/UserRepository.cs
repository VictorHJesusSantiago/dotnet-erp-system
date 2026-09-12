using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class UserRepository : Repository<ApplicationUser>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context) { }
    public async Task<ApplicationUser?> GetByEmailAsync(string email) =>
        await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    public async Task<ApplicationUser?> GetByUserNameAsync(string userName) =>
        await _dbSet.FirstOrDefaultAsync(u => u.UserName == userName);
    public async Task<IReadOnlyList<ApplicationUser>> GetActiveUsersAsync() =>
        await _dbSet.Where(u => u.Status == UserStatus.Active).ToListAsync();
    public async Task<ApplicationUser?> GetWithRolesAsync(Guid id) =>
        await _dbSet.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstOrDefaultAsync(u => u.Id == id);
    public async Task<bool> EmailExistsAsync(string email) =>
        await _dbSet.AnyAsync(u => u.Email == email);
}
