using ERP.Application.DTOs.ProjectManagement;
using MediatR;

namespace ERP.Application.Features.ProjectManagement.Reports.Commands;

public record GenerateProjectReportCommand(
    Guid ProjectId,
    string ReportType,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Format = null
) : IRequest<ProjectReportDto>;

public record ScheduleProjectReportCommand(
    Guid ProjectId,
    string ReportType,
    string Frequency,
    DateTime StartDate,
    DateTime? EndDate,
    List<string> Recipients
) : IRequest<string>;

public record CancelScheduledReportCommand(string ScheduleId) : IRequest<Unit>;

public class ProjectReportDto
{
    public Guid Id { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? GeneratedBy { get; set; }
    public string? FileUrl { get; set; }
    public string? Format { get; set; }
    public Dictionary<string, object> Data { get; set; } = new();
}
