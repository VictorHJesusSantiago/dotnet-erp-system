using MediatR;

namespace ERP.Application.Features.Reporting.Dashboards.Commands;

public record CreateDashboardCommand(
    string Name,
    string? Description,
    string? Layout,
    bool IsDefault,
    bool IsPublic
) : IRequest<Guid>;

public record UpdateDashboardCommand(
    Guid Id,
    string Name,
    string? Description,
    string? Layout,
    bool IsDefault,
    bool IsPublic
) : IRequest<Unit>;

public record DeleteDashboardCommand(Guid Id) : IRequest<Unit>;

public record AddWidgetCommand(
    Guid DashboardId,
    string Name,
    string WidgetType,
    string? DataSource,
    Dictionary<string, object>? Configuration,
    int Position,
    int Width,
    int Height
) : IRequest<Guid>;

public record UpdateWidgetCommand(
    Guid WidgetId,
    string Name,
    string? DataSource,
    Dictionary<string, object>? Configuration,
    int Position,
    int Width,
    int Height
) : IRequest<Unit>;

public record RemoveWidgetCommand(Guid WidgetId) : IRequest<Unit>;

public record RefreshWidgetCommand(Guid WidgetId) : IRequest<WidgetDataDto>;

public record RefreshDashboardCommand(Guid DashboardId) : IRequest<DashboardDataDto>;

public record ShareDashboardCommand(
    Guid DashboardId,
    Guid UserId,
    string Permission
) : IRequest<Unit>;

public record RevokeDashboardShareCommand(Guid DashboardId, Guid UserId) : IRequest<Unit>;

public class WidgetDataDto
{
    public Guid WidgetId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WidgetType { get; set; } = string.Empty;
    public Dictionary<string, object> Data { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}

public class DashboardDataDto
{
    public Guid DashboardId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<WidgetDataDto> Widgets { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}
