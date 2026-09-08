using MediatR;

namespace ERP.Application.Features.Reporting.Dashboards.Queries;

public record GetDashboardsQuery(
    string? SearchTerm = null,
    bool? IsPublic = null,
    Guid? OwnerId = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<DashboardListDto>>;

public record GetDashboardByIdQuery(Guid Id) : IRequest<DashboardDetailDto>;

public record GetDashboardDataQuery(Guid Id) : IRequest<DashboardDataDto>;

public record GetDashboardWidgetsQuery(Guid DashboardId) : IRequest<IReadOnlyList<WidgetDto>>;

public record GetWidgetByIdQuery(Guid Id) : IRequest<WidgetDetailDto>;

public record GetWidgetDataQuery(Guid WidgetId) : IRequest<WidgetDataDto>;

public record GetDashboardSharesQuery(Guid DashboardId) : IRequest<IReadOnlyList<DashboardShareDto>>;

public record GetKPIsQuery() : IRequest<IReadOnlyList<KPIDto>>;

public record GetKPIByIdQuery(Guid Id) : IRequest<KPIDetailDto>;

public record GetKPIValuesQuery(
    Guid KPIId,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<IReadOnlyList<KPIValueDto>>;

public class DashboardListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public bool IsPublic { get; set; }
    public int WidgetCount { get; set; }
    public string? OwnerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}

public class DashboardDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Layout { get; set; }
    public bool IsDefault { get; set; }
    public bool IsPublic { get; set; }
    public string? OwnerName { get; set; }
    public List<WidgetDto> Widgets { get; set; } = new();
    public List<DashboardShareDto> Shares { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class WidgetDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WidgetType { get; set; } = string.Empty;
    public string? DataSource { get; set; }
    public int Position { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public DateTime? LastUpdated { get; set; }
}

public class WidgetDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WidgetType { get; set; } = string.Empty;
    public string? DataSource { get; set; }
    public Dictionary<string, object>? Configuration { get; set; }
    public int Position { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public Dictionary<string, object>? Data { get; set; }
    public DateTime? LastUpdated { get; set; }
}

public class DashboardShareDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; }
}

public class KPIDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentValue { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal Achievement => TargetValue > 0 ? (CurrentValue / TargetValue.Value) * 100 : 0;
    public string? Trend { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class KPIDetailDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Formula { get; set; } = string.Empty;
    public string DataSource { get; set; } = string.Empty;
    public decimal CurrentValue { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public List<KPIValueDto> History { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class KPIValueDto
{
    public DateTime Date { get; set; }
    public decimal Value { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal? PreviousValue { get; set; }
    public decimal Change => PreviousValue.HasValue && PreviousValue != 0
        ? ((Value - PreviousValue.Value) / PreviousValue.Value) * 100
        : 0;
}
