using ERP.Domain.Entities.UserManagement;

namespace ERP.Domain.Interfaces;

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetByNameAsync(string name);
    Task<IReadOnlyList<Role>> GetActiveRolesAsync();
    Task<Role?> GetWithPermissionsAsync(Guid id);
}
