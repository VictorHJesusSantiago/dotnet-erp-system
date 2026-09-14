using ERP.Application.Interfaces;

namespace ERP.Web.BackgroundServices;

public class EmailProcessingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EmailProcessingService> _logger;
    public EmailProcessingService(IServiceProvider serviceProvider, ILogger<EmailProcessingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Email Processing Service is starting.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Email Processing Service is processing queue.");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email Processing Service encountered an error.");
            }
        }
        _logger.LogInformation("Email Processing Service is stopping.");
    }
}
