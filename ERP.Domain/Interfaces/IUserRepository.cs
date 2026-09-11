using ERP.Domain.Entities.UserManagement;

namespace ERP.Domain.Interfaces;

public interface IUserRepository : IRepository<ApplicationUser>
{
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<ApplicationUser?> GetByUserNameAsync(string userName);
    Task<IReadOnlyList<ApplicationUser>> GetActiveUsersAsync();
    Task<ApplicationUser?> GetWithRolesAsync(Guid id);
    Task<bool> EmailExistsAsync(string email);
}
