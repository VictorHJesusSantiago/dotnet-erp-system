using ERP.Domain.Entities.Reporting;

namespace ERP.Domain.Interfaces;

public interface IDashboardRepository : IRepository<Dashboard>
{
    Task<Dashboard?> GetDefaultDashboardAsync();
    Task<IReadOnlyList<Dashboard>> GetByOwnerAsync(string ownerId);
    Task<Dashboard?> GetWithWidgetsAsync(Guid id);
}
