using ERP.Domain.Entities.CRM;
using MediatR;

namespace ERP.Application.DTOs.CRM;

public class CreateLeadCommand : IRequest<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public string? AssignedTo { get; set; }
    public string? CampaignId { get; set; }
    public string Notes { get; set; } = string.Empty;
}
