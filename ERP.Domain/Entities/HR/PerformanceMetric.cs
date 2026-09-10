using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class PerformanceMetric : BaseEntity
{
    public Guid PerformanceReviewId { get; set; }
    public PerformanceReview PerformanceReview { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Rating { get; set; }
    public string? Comments { get; set; }
    public string TargetValue { get; set; } = string.Empty;
    public string ActualValue { get; set; } = string.Empty;
}
