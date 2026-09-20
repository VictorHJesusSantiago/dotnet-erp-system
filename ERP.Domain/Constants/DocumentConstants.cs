namespace ERP.Domain.Constants;

public static class DocumentConstants
{
    public const int MaxDocumentNameLength = 200;
    public const int MaxDocumentCodeLength = 20;
    public const int MaxFileNameLength = 255;
    public const int MaxContentTypeLength = 100;
    public const int MaxFilePathLength = 500;
    public const int MaxDescriptionLength = 2000;
    public const int MaxNotesLength = 2000;
    public const int MaxTypeNameLength = 100;
    public const int MaxTypeCodeLength = 20;
    public const int MaxFolderNameLength = 100;
    public const int MaxFolderPathLength = 500;
    public const int MaxTemplateCodeLength = 20;
    public const int MaxTemplateNameLength = 200;
    public const int MaxApprovalStatusLength = 50;
    public const int MaxVersionNumberLength = 20;
    public const long MaxFileSizeBytes = 104857600;
    public const int MaxVersionsPerDocument = 100;
    public const int MaxApproversPerDocument = 20;
    public static readonly string[] AllowedFileTypes = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".csv", ".jpg", ".jpeg", ".png", ".gif" };
}
