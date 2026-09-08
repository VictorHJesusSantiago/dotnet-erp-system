using MediatR;

namespace ERP.Application.Features.Integration.Webhooks.Commands;

public record CreateWebhookCommand(
    string Name,
    string Url,
    string? Secret,
    List<string> Events,
    bool IsActive
) : IRequest<Guid>;

public record UpdateWebhookCommand(
    Guid Id,
    string Name,
    string Url,
    string? Secret,
    List<string> Events,
    bool IsActive
) : IRequest<Unit>;

public record DeleteWebhookCommand(Guid Id) : IRequest<Unit>;

public record TestWebhookCommand(Guid Id) : IRequest<WebhookTestResultDto>;

public record TriggerWebhookCommand(
    Guid WebhookId,
    string EventName,
    Dictionary<string, object> Payload
) : IRequest<WebhookTriggerResultDto>;

public class WebhookTestResultDto
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? ErrorMessage { get; set; }
    public TimeSpan ResponseTime { get; set; }
}

public class WebhookTriggerResultDto
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? ErrorMessage { get; set; }
}
