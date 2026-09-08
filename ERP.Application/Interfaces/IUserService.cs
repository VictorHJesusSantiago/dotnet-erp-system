using ERP.Domain.Entities.UserManagement;

namespace ERP.Application.Interfaces;

public interface IUserService
{
    Task<ApplicationUser?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<ApplicationUser>> GetAllAsync();
    Task<ApplicationUser> CreateAsync(ApplicationUser user);
    Task UpdateAsync(ApplicationUser user);
    Task DeleteAsync(Guid id);
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
