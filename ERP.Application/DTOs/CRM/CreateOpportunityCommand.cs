using MediatR;

namespace ERP.Application.DTOs.CRM;

public class CreateOpportunityCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string ContactId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal? Probability { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public string? AssignedTo { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
