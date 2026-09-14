using System.Collections.Concurrent;

namespace ERP.Web.Hubs;

public class RealTimeReportingHub : Microsoft.AspNetCore.SignalR.Hub
{
    private static readonly ConcurrentDictionary<string, string> _reportSubscriptions = new();

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SubscribeToReport(string reportId)
    {
        _reportSubscriptions.AddOrUpdate(Context.ConnectionId, reportId, (_, _) => reportId);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"report_{reportId}");
    }

    public async Task UnsubscribeFromReport(string reportId)
    {
        _reportSubscriptions.TryRemove(Context.ConnectionId, out _);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"report_{reportId}");
    }

    public async Task ReportProgress(string reportId, int percentage, string status)
    {
        await Clients.Group($"report_{reportId}").SendAsync("ReportProgress", percentage, status);
    }

    public async Task ReportComplete(string reportId, string downloadUrl)
    {
        await Clients.Group($"report_{reportId}").SendAsync("ReportComplete", downloadUrl);
    }

    public async Task ReportError(string reportId, string errorMessage)
    {
        await Clients.Group($"report_{reportId}").SendAsync("ReportError", errorMessage);
    }

    public async Task LiveUpdate(string metricName, decimal value)
    {
        await Clients.All.SendAsync("LiveMetricUpdate", metricName, value, DateTime.UtcNow);
    }
}
