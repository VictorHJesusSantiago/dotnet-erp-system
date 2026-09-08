using MediatR;

namespace ERP.Application.Features.Reporting.Reports.Commands;

public record GenerateReportCommand(
    string ReportType,
    Dictionary<string, object> Parameters,
    string? Format = null,
    string? FileName = null
) : IRequest<ReportResultDto>;

public record ScheduleReportCommand(
    string ReportType,
    Dictionary<string, object> Parameters,
    string Frequency,
    DateTime StartDate,
    DateTime? EndDate,
    List<string> Recipients,
    string? Format = null
) : IRequest<string>;

public record CancelScheduledReportCommand(string ScheduleId) : IRequest<Unit>;

public record DeleteScheduledReportCommand(string ScheduleId) : IRequest<Unit>;

public record CreateReportTemplateCommand(
    string Name,
    string Description,
    string ReportType,
    string? DataSource,
    string? Layout,
    Dictionary<string, object>? DefaultParameters
) : IRequest<Guid>;

public record UpdateReportTemplateCommand(
    Guid Id,
    string Name,
    string Description,
    string? Layout,
    Dictionary<string, object>? DefaultParameters
) : IRequest<Unit>;

public record DeleteReportTemplateCommand(Guid Id) : IRequest<Unit>;

public record ShareReportCommand(
    string ReportId,
    Guid UserId,
    string Permission
) : IRequest<Unit>;

public record RevokeReportShareCommand(string ReportId, Guid UserId) : IRequest<Unit>;

public class ReportResultDto
{
    public Guid Id { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? GeneratedBy { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}
