using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreatePerformanceReviewCommand : IRequest<Guid>
{
    public Guid EmployeeId { get; set; }
    public string ReviewPeriod { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
    public Guid ReviewerId { get; set; }
    public decimal OverallRating { get; set; }
    public string Strengths { get; set; } = string.Empty;
    public string AreasForImprovement { get; set; } = string.Empty;
    public string Goals { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}
