using MediatR;

namespace ERP.Application.Features.Reporting.Reports.Queries;

public record GetReportTypesQuery() : IRequest<IReadOnlyList<ReportTypeDto>>;

public record GetReportTemplatesQuery(
    string? ReportType = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ReportTemplateDto>>;

public record GetReportTemplateByIdQuery(Guid Id) : IRequest<ReportTemplateDetailDto>;

public record GetScheduledReportsQuery(
    string? ReportType = null,
    bool? IsActive = null
) : IRequest<IReadOnlyList<ScheduledReportDto>>;

public record GetScheduledReportByIdQuery(string ScheduleId) : IRequest<ScheduledReportDto>;

public record GetReportHistoryQuery(
    string? ReportType = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ReportHistoryDto>>;

public record GetReportHistoryByIdQuery(Guid Id) : IRequest<ReportHistoryDto>;

public record DownloadReportQuery(Guid ReportId) : IRequest<ReportDownloadDto>;

public record GetReportSharesQuery(string ReportId) : IRequest<IReadOnlyList<ReportShareDto>>;

public class ReportTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> AvailableFormats { get; set; } = new();
    public Dictionary<string, string> Parameters { get; set; } = new();
}

public class ReportTemplateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReportTemplateDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public string? DataSource { get; set; }
    public string? Layout { get; set; }
    public Dictionary<string, object>? DefaultParameters { get; set; }
    public bool IsDefault { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ScheduledReportDto
{
    public string Id { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? NextRunDate { get; set; }
    public List<string> Recipients { get; set; } = new();
    public bool IsActive { get; set; }
    public string? Format { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class ReportHistoryDto
{
    public Guid Id { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public string? Format { get; set; }
    public long FileSize { get; set; }
    public string? GeneratedBy { get; set; }
    public DateTime GeneratedAt { get; set; }
    public bool IsScheduled { get; set; }
}

public class ReportDownloadDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
}

public class ReportShareDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; }
}

public class PaginatedList<T>
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
