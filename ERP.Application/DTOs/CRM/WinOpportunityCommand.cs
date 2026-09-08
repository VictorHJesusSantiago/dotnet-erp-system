using MediatR;

namespace ERP.Application.DTOs.CRM;

public class WinOpportunityCommand : IRequest<Unit>
{
    public Guid OpportunityId { get; set; }
    public decimal Revenue { get; set; }
}
