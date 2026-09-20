namespace ERP.Domain.Constants;

public static class EmailConstants
{
    public const int MaxTemplateNameLength = 100;
    public const int MaxTemplateCodeLength = 20;
    public const int MaxSubjectLength = 200;
    public const int MaxBodyLength = 50000;
    public const int MaxToLength = 255;
    public const int MaxCcLength = 255;
    public const int MaxBccLength = 255;
    public const int MaxFromLength = 255;
    public const int MaxReplyToLength = 255;
    public const int MaxPriorityLength = 20;
    public const int MaxStatusLength = 50;
    public const int MaxFileTypeLength = 50;
    public const int MaxFileNameLength = 255;
    public const long MaxAttachmentSizeBytes = 10485760;
    public const int MaxAttachmentsPerEmail = 10;
    public const int MaxBulkEmailsPerBatch = 100;
    public const int DefaultRetryCount = 3;
    public const int MaxRetryCount = 10;
    public const int DefaultExpiryHours = 24;
    public const int MaxExpiryHours = 168;
    public static readonly string[] AllowedAttachmentTypes = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".csv", ".png", ".jpg", ".jpeg" };
}
