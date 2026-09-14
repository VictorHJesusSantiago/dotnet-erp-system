using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERP.Web.Filters;

public class ModelStateValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Any() == true)
                .ToDictionary(
                    e => e.Key,
                    e => e.Value!.Errors.Select(err => err.ErrorMessage).ToArray()
                );

            context.Result = new BadRequestObjectResult(new
            {
                Success = false,
                Message = "Validation failed",
                Errors = errors
            });
            return;
        }

        await next();
    }
}

public class ResponseWrappingFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.Result is ObjectResult objectResult && objectResult.StatusCode is null or 200)
        {
            var wrappedResponse = new
            {
                Success = true,
                Data = objectResult.Value,
                Timestamp = DateTime.UtcNow
            };
            objectResult.Value = wrappedResponse;
        }
    }
}

public class ApiKeyAuthFilter : IAsyncActionFilter
{
    private const string ApiKeyHeader = "X-Api-Key";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeader, out var extractedApiKey))
        {
            context.Result = new UnauthorizedObjectResult("API Key missing");
            return;
        }

        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var validApiKey = configuration.GetValue<string>("ApiKey");

        if (!validApiKey?.Equals(extractedApiKey) == true)
        {
            context.Result = new UnauthorizedObjectResult("Invalid API Key");
            return;
        }

        await next();
    }
}

public class AuditActionFilter : IAsyncActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = context.HttpContext.User?.Identity?.Name ?? "anonymous";
        var action = context.ActionDescriptor.RouteValues["action"];
        var controller = context.ActionDescriptor.RouteValues["controller"];

        _logger.LogInformation("User {UserId} executing {Controller}.{Action}", userId, controller, action);

        await next();

        if (context.Exception != null)
        {
            _logger.LogWarning("User {UserId} encountered error in {Controller}.{Action}: {Error}",
                userId, controller, action, context.Exception.Message);
        }
    }
}

public class ResponseCacheFilter : IAsyncActionFilter
{
    private readonly int _duration;

    public ResponseCacheFilter(int duration = 60)
    {
        _duration = duration;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["Cache-Control"] = $"public, max-age={_duration}";
        context.HttpContext.Response.Headers["ETag"] = $"\"{Guid.NewGuid()}\"";

        await next();
    }
}

public class CompressionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["Vary"] = "Accept-Encoding";
        await next();
    }
}
