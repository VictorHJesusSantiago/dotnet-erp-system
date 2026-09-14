using System.Collections.Concurrent;

namespace ERP.Web.Hubs;

public class DashboardHub : Microsoft.AspNetCore.SignalR.Hub
{
    private static readonly ConcurrentDictionary<string, HashSet<string>> _dashboardSubscriptions = new();

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        foreach (var dashboardId in _dashboardSubscriptions.Keys)
        {
            _dashboardSubscriptions.TryGetValue(dashboardId, out var connections);
            connections?.Remove(Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SubscribeToDashboard(string dashboardId)
    {
        if (!_dashboardSubscriptions.ContainsKey(dashboardId))
        {
            _dashboardSubscriptions[dashboardId] = new HashSet<string>();
        }

        _dashboardSubscriptions[dashboardId].Add(Context.ConnectionId);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"dashboard_{dashboardId}");
    }

    public async Task UnsubscribeFromDashboard(string dashboardId)
    {
        if (_dashboardSubscriptions.TryGetValue(dashboardId, out var connections))
        {
            connections.Remove(Context.ConnectionId);
        }

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"dashboard_{dashboardId}");
    }

    public async Task RefreshDashboard(string dashboardId)
    {
        await Clients.Group($"dashboard_{dashboardId}").SendAsync("DashboardRefresh", dashboardId);
    }

    public async Task UpdateWidget(string dashboardId, string widgetId, object data)
    {
        await Clients.Group($"dashboard_{dashboardId}").SendAsync("WidgetUpdate", widgetId, data);
    }

    public async Task BroadcastKPIUpdate(string kpiName, decimal value, decimal previousValue)
    {
        await Clients.All.SendAsync("KPIUpdate", kpiName, value, previousValue);
    }
}
