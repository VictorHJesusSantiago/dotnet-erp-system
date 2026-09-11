using ERP.Domain.Entities.CRM;

namespace ERP.Domain.Interfaces;

public interface IOpportunityRepository : IRepository<Opportunity>
{
    Task<IReadOnlyList<Opportunity>> GetByStageAsync(OpportunityStage stage);
    Task<IReadOnlyList<Opportunity>> GetByAssignedToAsync(string assignedTo);
    Task<IReadOnlyList<Opportunity>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Opportunity?> GetWithActivitiesAsync(Guid id);
}
