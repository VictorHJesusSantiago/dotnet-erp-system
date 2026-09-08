using MediatR;

namespace ERP.Application.DTOs.ProjectManagement;

public class CreateTimeEntryCommand : IRequest<Guid>
{
    public Guid ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsBillable { get; set; } = true;
    public string? Category { get; set; }
}
