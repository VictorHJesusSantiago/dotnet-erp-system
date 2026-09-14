using System.Collections.Concurrent;

namespace ERP.Web.Hubs;

public class ChatHub : Microsoft.AspNetCore.SignalR.Hub
{
    private static readonly ConcurrentDictionary<string, HashSet<string>> _roomConnections = new();

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        foreach (var roomId in _roomConnections.Keys)
        {
            _roomConnections.TryGetValue(roomId, out var connections);
            connections?.Remove(Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string roomId)
    {
        if (!_roomConnections.ContainsKey(roomId))
        {
            _roomConnections[roomId] = new HashSet<string>();
        }

        _roomConnections[roomId].Add(Context.ConnectionId);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"chat_{roomId}");
        await Clients.Group($"chat_{roomId}").SendAsync("UserJoined", Context.UserIdentifier, DateTime.UtcNow);
    }

    public async Task LeaveRoom(string roomId)
    {
        if (_roomConnections.TryGetValue(roomId, out var connections))
        {
            connections.Remove(Context.ConnectionId);
        }

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"chat_{roomId}");
        await Clients.Group($"chat_{roomId}").SendAsync("UserLeft", Context.UserIdentifier, DateTime.UtcNow);
    }

    public async Task SendMessage(string roomId, string message)
    {
        await Clients.Group($"chat_{roomId}").SendAsync("ReceiveMessage", Context.UserIdentifier, message, DateTime.UtcNow);
    }

    public async Task SendTypingIndicator(string roomId)
    {
        await Clients.OthersInGroup($"chat_{roomId}").SendAsync("UserTyping", Context.UserIdentifier);
    }

    public async Task MarkAsRead(string roomId, string messageId)
    {
        await Clients.Group($"chat_{roomId}").SendAsync("MessageRead", Context.UserIdentifier, messageId);
    }

    public async Task SendPrivateMessage(string userId, string message)
    {
        await Clients.User(userId).SendAsync("ReceivePrivateMessage", Context.UserIdentifier, message, DateTime.UtcNow);
    }
}
