using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.SMS;

public class SMSService : ISMSService
{
    private readonly ILogger<SMSService> _logger;

    public SMSService(ILogger<SMSService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending SMS to {PhoneNumber}", phoneNumber);
        await Task.CompletedTask;
        return true;
    }

    public async Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken cancellationToken = default)
    {
        foreach (var phone in phoneNumbers)
        {
            _logger.LogInformation("Sending bulk SMS to {PhoneNumber}", phone);
        }
        await Task.CompletedTask;
        return true;
    }

    public async Task<bool> SendTemplatedAsync(string phoneNumber, string templateName, Dictionary<string, string> parameters, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending templated SMS to {PhoneNumber} using template {TemplateName}", phoneNumber, templateName);
        await Task.CompletedTask;
        return true;
    }
}
