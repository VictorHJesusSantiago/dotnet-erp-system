namespace ERP.Infrastructure.Services.SMS;

public interface ISMSService
{
    Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
    Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken cancellationToken = default);
    Task<bool> SendTemplatedAsync(string phoneNumber, string templateName, Dictionary<string, string> parameters, CancellationToken cancellationToken = default);
}
