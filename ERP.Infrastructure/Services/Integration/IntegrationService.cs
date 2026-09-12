using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Integration;

public class IntegrationService : IIntegrationService
{
    private readonly ILogger<IntegrationService> _logger;
    private readonly HttpClient _httpClient;

    public IntegrationService(ILogger<IntegrationService> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<IntegrationResult> SendAsync(string url, object data, Dictionary<string, string>? headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Sending integration request to {Url}", url);
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            if (headers != null)
            {
                foreach (var header in headers)
                {
                    _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            var response = await _httpClient.PostAsync(url, content, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            return new IntegrationResult
            {
                Success = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                ResponseBody = responseBody
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Integration request failed for {Url}", url);
            return new IntegrationResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<IntegrationResult> GetAsync(string url, Dictionary<string, string>? headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Sending GET integration request to {Url}", url);
            var response = await _httpClient.GetAsync(url, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            return new IntegrationResult
            {
                Success = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                ResponseBody = responseBody
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Integration GET request failed for {Url}", url);
            return new IntegrationResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<bool> TestConnectionAsync(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

public class IntegrationResult
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IIntegrationService
{
    Task<IntegrationResult> SendAsync(string url, object data, Dictionary<string, string>? headers = null, CancellationToken cancellationToken = default);
    Task<IntegrationResult> GetAsync(string url, Dictionary<string, string>? headers = null, CancellationToken cancellationToken = default);
    Task<bool> TestConnectionAsync(string url, CancellationToken cancellationToken = default);
}
