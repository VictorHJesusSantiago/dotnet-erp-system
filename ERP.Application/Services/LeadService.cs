using ERP.Application.Interfaces;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class LeadService : ILeadService
{
    private readonly ILeadRepository _leadRepository;
    public LeadService(ILeadRepository leadRepository) => _leadRepository = leadRepository;
    public async Task<Lead?> GetByIdAsync(Guid id) => await _leadRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Lead>> GetAllAsync() => await _leadRepository.GetAllAsync();
    public async Task<Lead> CreateAsync(Lead lead) => await _leadRepository.AddAsync(lead);
    public async Task UpdateAsync(Lead lead) => await _leadRepository.UpdateAsync(lead);
    public async Task DeleteAsync(Guid id) => await _leadRepository.DeleteAsync(id);
    public async Task ConvertAsync(Guid leadId, Guid? customerId, Guid? opportunityId)
    {
        var lead = await _leadRepository.GetByIdAsync(leadId);
        if (lead == null) throw new Exception("Lead not found.");
        lead.Status = LeadStatus.Converted;
        lead.ConvertedDate = DateTime.UtcNow;
        lead.ConvertedCustomerId = customerId;
        lead.ConvertedOpportunityId = opportunityId;
        await _leadRepository.UpdateAsync(lead);
        lead.AddDomainEvent(new LeadConvertedEvent(lead, customerId, opportunityId));
    }
    public async Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status) =>
        await _leadRepository.GetByStatusAsync(status);
}
