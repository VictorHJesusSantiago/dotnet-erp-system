using ERP.Domain.Entities.CRM;

namespace ERP.Application.Interfaces;

public interface ILeadService
{
    Task<Lead?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Lead>> GetAllAsync();
    Task<Lead> CreateAsync(Lead lead);
    Task UpdateAsync(Lead lead);
    Task DeleteAsync(Guid id);
    Task ConvertAsync(Guid leadId, Guid? customerId, Guid? opportunityId);
    Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status);
}
