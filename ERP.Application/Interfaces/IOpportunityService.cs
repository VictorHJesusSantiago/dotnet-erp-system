using ERP.Domain.Entities.CRM;

namespace ERP.Application.Interfaces;

public interface IOpportunityService
{
    Task<Opportunity?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Opportunity>> GetAllAsync();
    Task<Opportunity> CreateAsync(Opportunity opportunity);
    Task UpdateAsync(Opportunity opportunity);
    Task DeleteAsync(Guid id);
    Task WinAsync(Guid id, decimal revenue);
    Task LoseAsync(Guid id, string reason);
}
