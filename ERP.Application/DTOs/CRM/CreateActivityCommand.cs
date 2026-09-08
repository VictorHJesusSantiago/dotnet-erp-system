using ERP.Domain.Entities.CRM;
using MediatR;

namespace ERP.Application.DTOs.CRM;

public class CreateActivityCommand : IRequest<Guid>
{
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ActivityType Type { get; set; }
    public ActivityPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? ContactId { get; set; }
}
