using ERP.Domain.Entities.Integration;

namespace ERP.Domain.Interfaces;

public interface IExternalSystemRepository : IRepository<ExternalSystem>
{
    Task<IReadOnlyList<ExternalSystem>> GetActiveSystemsAsync();
    Task<ExternalSystem?> GetByNameAsync(string name);
    Task<IReadOnlyList<ExternalSystem>> GetByTypeAsync(ExternalSystemType type);
}
