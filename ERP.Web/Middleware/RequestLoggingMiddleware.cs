using System.Diagnostics;

namespace ERP.Web.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var request = context.Request;
        _logger.LogInformation("HTTP {Method} {Path}", request.Method, request.Path);
        await _next(context);
        stopwatch.Stop();
        _logger.LogInformation("HTTP {Method} {Path} completed in {ElapsedMs}ms with status {StatusCode}",
            request.Method, request.Path, stopwatch.ElapsedMilliseconds, context.Response.StatusCode);
    }
}
