using ERP.Domain.Entities.Reporting;

namespace ERP.Application.Interfaces;

public interface IDashboardService
{
    Task<Dashboard?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Dashboard>> GetAllAsync();
    Task<Dashboard> CreateAsync(Dashboard dashboard);
    Task UpdateAsync(Dashboard dashboard);
    Task DeleteAsync(Guid id);
    Task<Dashboard?> GetDefaultDashboardAsync();
    Task<Dashboard?> GetWithWidgetsAsync(Guid id);
}
