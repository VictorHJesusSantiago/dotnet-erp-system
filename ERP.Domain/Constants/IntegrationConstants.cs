namespace ERP.Domain.Constants;

public static class IntegrationConstants
{
    public const int MaxSystemNameLength = 100;
    public const int MaxSystemCodeLength = 20;
    public const int MaxApiKeyLength = 500;
    public const int MaxApiUrlLength = 500;
    public const int MaxSyncLogMessageLength = 2000;
    public const int MaxWebhookNameLength = 100;
    public const int MaxWebhookUrlLength = 500;
    public const int MaxWebhookSecretLength = 200;
    public const int MaxConnectorNameLength = 100;
    public const int MaxConnectorCodeLength = 20;
    public const int MaxConnectorUrlLength = 500;
    public const int MaxConnectorApiKeyLength = 500;
    public const int MaxMappingNameLength = 100;
    public const int MaxMappingCodeLength = 20;
    public const int MaxEndpointLength = 500;
    public const int MaxMethodLength = 10;
    public const int MaxHeadersLength = 2000;
    public const int MaxBodyLength = 10000;
    public const int MaxResponseLength = 10000;
    public const int DefaultRetryCount = 3;
    public const int MaxRetryCount = 10;
    public const int DefaultTimeoutSeconds = 30;
    public const int MaxTimeoutSeconds = 300;
    public const int MaxPayloadSizeBytes = 10485760;
}
