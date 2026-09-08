using ERP.Domain.Entities.ProjectManagement;
using MediatR;

namespace ERP.Application.DTOs.ProjectManagement;

public class CreateProjectCommand : IRequest<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public decimal EstimatedHours { get; set; }
    public ProjectPriority Priority { get; set; }
    public string ProjectManagerId { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
}
