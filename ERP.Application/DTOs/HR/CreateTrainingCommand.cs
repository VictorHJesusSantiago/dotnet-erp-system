using ERP.Domain.Entities.HR;
using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreateTrainingCommand : IRequest<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TrainingCategory Category { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Hours { get; set; }
    public decimal Cost { get; set; }
    public int MaxParticipants { get; set; }
    public bool IsMandatory { get; set; }
}
