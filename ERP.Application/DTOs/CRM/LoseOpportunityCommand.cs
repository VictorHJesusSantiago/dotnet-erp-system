using MediatR;

namespace ERP.Application.DTOs.CRM;

public class LoseOpportunityCommand : IRequest<Unit>
{
    public Guid OpportunityId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
