using MediatR;

namespace ERP.Application.DTOs.ProjectManagement;

public class CreateMilestoneCommand : IRequest<Guid>
{
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public decimal? Amount { get; set; }
    public bool IsBillable { get; set; }
}
