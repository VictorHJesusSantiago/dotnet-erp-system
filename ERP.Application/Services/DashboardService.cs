using ERP.Application.Interfaces;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;
    public DashboardService(IDashboardRepository dashboardRepository) => _dashboardRepository = dashboardRepository;
    public async Task<Dashboard?> GetByIdAsync(Guid id) => await _dashboardRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Dashboard>> GetAllAsync() => await _dashboardRepository.GetAllAsync();
    public async Task<Dashboard> CreateAsync(Dashboard dashboard) => await _dashboardRepository.AddAsync(dashboard);
    public async Task UpdateAsync(Dashboard dashboard) => await _dashboardRepository.UpdateAsync(dashboard);
    public async Task DeleteAsync(Guid id) => await _dashboardRepository.DeleteAsync(id);
    public async Task<Dashboard?> GetDefaultDashboardAsync() => await _dashboardRepository.GetDefaultDashboardAsync();
    public async Task<Dashboard?> GetWithWidgetsAsync(Guid id) =>
        await _dashboardRepository.GetWithWidgetsAsync(id);
}
