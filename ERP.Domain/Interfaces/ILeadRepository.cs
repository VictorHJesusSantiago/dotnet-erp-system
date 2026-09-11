using ERP.Domain.Entities.CRM;

namespace ERP.Domain.Interfaces;

public interface ILeadRepository : IRepository<Lead>
{
    Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status);
    Task<IReadOnlyList<Lead>> GetByAssignedToAsync(string assignedTo);
    Task<IReadOnlyList<Lead>> GetBySourceAsync(LeadSource source);
    Task<Lead?> GetWithActivitiesAsync(Guid id);
}
