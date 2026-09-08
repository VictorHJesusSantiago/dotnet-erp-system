using ERP.Domain.Entities.CRM;
using MediatR;

namespace ERP.Application.DTOs.CRM;

public class CreateCampaignCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CampaignType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public int ExpectedLeads { get; set; }
    public decimal ExpectedRevenue { get; set; }
    public string TargetAudience { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
}
