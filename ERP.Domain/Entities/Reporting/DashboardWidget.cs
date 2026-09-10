using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class DashboardWidget : BaseEntity
{
    public Guid DashboardId { get; set; }
    public Dashboard Dashboard { get; set; } = null!;
    public Guid WidgetId { get; set; }
    public Widget Widget { get; set; } = null!;
    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string? Configuration { get; set; }
    public bool IsVisible { get; set; } = true;
    public int SortOrder { get; set; }
}
