using ERP.Domain.Entities.ProjectManagement;
using MediatR;

namespace ERP.Application.DTOs.ProjectManagement;

public class CreateTaskCommand : IRequest<Guid>
{
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal EstimatedHours { get; set; }
    public string? AssignedTo { get; set; }
    public bool IsBillable { get; set; } = true;
    public string Tags { get; set; } = string.Empty;
}
