using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Web.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    public NotificationsController(INotificationService notificationService) => _notificationService = notificationService;
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserNotifications(string userId) =>
        Ok(await _notificationService.GetUserNotificationsAsync(userId));
    [HttpGet("user/{userId}/unread-count")]
    public async Task<IActionResult> GetUnreadCount(string userId) =>
        Ok(await _notificationService.GetUnreadCountAsync(userId));
    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id) { await _notificationService.MarkAsReadAsync(id); return NoContent(); }
    [HttpPost("user/{userId}/read-all")]
    public async Task<IActionResult> MarkAllAsRead(string userId) { await _notificationService.MarkAllAsReadAsync(userId); return NoContent(); }
}
