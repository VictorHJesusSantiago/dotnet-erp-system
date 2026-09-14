using ERP.Application.Interfaces;

namespace ERP.Web.BackgroundServices;

public class NotificationProcessingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationProcessingService> _logger;
    public NotificationProcessingService(IServiceProvider serviceProvider, ILogger<NotificationProcessingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Processing Service is starting.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Notification Processing Service is processing queue.");
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Notification Processing Service encountered an error.");
            }
        }
        _logger.LogInformation("Notification Processing Service is stopping.");
    }
}
