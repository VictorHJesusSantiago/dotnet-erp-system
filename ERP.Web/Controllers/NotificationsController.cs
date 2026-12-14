using ERP.Application.Interfaces;
using ERP.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    public NotificationsController(INotificationService notificationService) => _notificationService = notificationService;
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserNotifications(string userId)
    {
        if (!CanAccessUser(userId)) return Forbid();
        return Ok(await _notificationService.GetUserNotificationsAsync(userId));
    }

    [HttpGet("user/{userId}/unread-count")]
    public async Task<IActionResult> GetUnreadCount(string userId)
    {
        if (!CanAccessUser(userId)) return Forbid();
        return Ok(await _notificationService.GetUnreadCountAsync(userId));
    }

    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var currentUserId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(currentUserId)) return Forbid();
        await _notificationService.MarkAsReadAsync(id, currentUserId);
        return NoContent();
    }

    [HttpPost("user/{userId}/read-all")]
    public async Task<IActionResult> MarkAllAsRead(string userId)
    {
        if (!CanAccessUser(userId)) return Forbid();
        await _notificationService.MarkAllAsReadAsync(userId);
        return NoContent();
    }

    private bool CanAccessUser(string requestedUserId)
    {
        var currentUserId = User.GetUserId();
        return !string.IsNullOrWhiteSpace(currentUserId)
            && string.Equals(currentUserId, requestedUserId, StringComparison.Ordinal);
    }
}
