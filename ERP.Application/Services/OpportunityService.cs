using ERP.Application.Interfaces;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class OpportunityService : IOpportunityService
{
    private readonly IOpportunityRepository _opportunityRepository;
    public OpportunityService(IOpportunityRepository opportunityRepository) => _opportunityRepository = opportunityRepository;
    public async Task<Opportunity?> GetByIdAsync(Guid id) => await _opportunityRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Opportunity>> GetAllAsync() => await _opportunityRepository.GetAllAsync();
    public async Task<Opportunity> CreateAsync(Opportunity opportunity) => await _opportunityRepository.AddAsync(opportunity);
    public async Task UpdateAsync(Opportunity opportunity) => await _opportunityRepository.UpdateAsync(opportunity);
    public async Task DeleteAsync(Guid id) => await _opportunityRepository.DeleteAsync(id);
    public async Task WinAsync(Guid id, decimal revenue)
    {
        var opp = await _opportunityRepository.GetByIdAsync(id);
        if (opp == null) throw new Exception("Opportunity not found.");
        opp.Status = OpportunityStatus.Won;
        opp.Stage = OpportunityStage.ClosedWon;
        opp.ActualRevenue = revenue;
        opp.ClosedDate = DateTime.UtcNow;
        await _opportunityRepository.UpdateAsync(opp);
        opp.AddDomainEvent(new OpportunityWonEvent(opp, revenue));
    }
    public async Task LoseAsync(Guid id, string reason)
    {
        var opp = await _opportunityRepository.GetByIdAsync(id);
        if (opp == null) throw new Exception("Opportunity not found.");
        opp.Status = OpportunityStatus.Lost;
        opp.Stage = OpportunityStage.ClosedLost;
        opp.LossReason = reason;
        opp.ClosedDate = DateTime.UtcNow;
        await _opportunityRepository.UpdateAsync(opp);
    }
}
