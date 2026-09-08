using MediatR;

namespace ERP.Application.DTOs.CRM;

public class ConvertLeadCommand : IRequest<Unit>
{
    public Guid LeadId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? OpportunityId { get; set; }
}
