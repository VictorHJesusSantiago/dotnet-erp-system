using ERP.Domain.Entities.CRM;

namespace ERP.Domain.Interfaces;

public interface ICampaignRepository : IRepository<Campaign>
{
    Task<IReadOnlyList<Campaign>> GetByStatusAsync(CampaignStatus status);
    Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync();
    Task<Campaign?> GetWithLeadsAsync(Guid id);
}
