namespace ERP.Domain.Constants;

public static class NotificationConstants
{
    public const int MaxTitleLength = 200;
    public const int MaxMessageLength = 2000;
    public const int MaxTypeLength = 50;
    public const int MaxChannelLength = 50;
    public const int MaxTemplateNameLength = 100;
    public const int MaxTemplateCodeLength = 20;
    public const int MaxTemplateSubjectLength = 200;
    public const int MaxTemplateBodyLength = 10000;
    public const int MaxLogMessageLength = 2000;
    public const int MaxRecipientLength = 200;
    public const int MaxStatusLength = 50;
    public const int MaxPriorityLength = 20;
    public const int DefaultExpiryDays = 30;
    public const int MaxExpiryDays = 365;
    public const int MaxNotificationsPerUser = 1000;
    public const int MaxBulkNotifications = 10000;
}
