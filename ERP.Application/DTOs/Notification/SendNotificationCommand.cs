using ERP.Domain.Entities.Notification;
using MediatR;

namespace ERP.Application.DTOs.Notification;

public class SendNotificationCommand : IRequest<Unit>
{
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? ActionUrl { get; set; }
}
