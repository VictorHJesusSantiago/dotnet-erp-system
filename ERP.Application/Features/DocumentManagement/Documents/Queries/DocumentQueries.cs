using MediatR;

namespace ERP.Application.Features.DocumentManagement.Documents.Queries;

public record GetDocumentsQuery(
    string? SearchTerm = null,
    Guid? FolderId = null,
    Guid? DocumentTypeId = null,
    string? Tags = null,
    DateTime? CreatedFrom = null,
    DateTime? CreatedTo = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<DocumentListDto>>;

public record GetDocumentByIdQuery(Guid Id) : IRequest<DocumentDetailDto>;

public record GetDocumentVersionsQuery(Guid DocumentId) : IRequest<IReadOnlyList<DocumentVersionDto>>;

public record GetDocumentVersionByIdQuery(Guid VersionId) : IRequest<DocumentVersionDto>;

public record DownloadDocumentQuery(Guid DocumentId, Guid? VersionId = null) : IRequest<DocumentDownloadDto>;

public record GetDocumentFoldersQuery() : IRequest<IReadOnlyList<DocumentFolderDto>>;

public record GetDocumentFolderByIdQuery(Guid Id) : IRequest<DocumentFolderDetailDto>;

public record GetDocumentTypesQuery() : IRequest<IReadOnlyList<DocumentTypeDto>>;

public record GetDocumentApprovalHistoryQuery(Guid DocumentId) : IRequest<IReadOnlyList<DocumentApprovalDto>>;

public record GetPendingApprovalsQuery(Guid UserId) : IRequest<IReadOnlyList<DocumentApprovalDto>>;

public record GetRecentDocumentsQuery(int Count = 10) : IRequest<IReadOnlyList<DocumentListDto>>;

public record ExportDocumentsQuery(string Format, List<string>? Columns = null, Guid? FolderId = null) : IRequest<byte[]>;

public class DocumentListDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string FolderName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public int VersionNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }
    public List<string> Tags { get; set; } = new();
}

public class DocumentDetailDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DocumentTypeId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public Guid FolderId { get; set; }
    public string FolderName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public int VersionNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<DocumentShareDto> Shares { get; set; } = new();
}

public class DocumentVersionDto
{
    public Guid Id { get; set; }
    public int VersionNumber { get; set; }
    public long FileSize { get; set; }
    public string? ChangeNotes { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DocumentDownloadDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
}

public class DocumentFolderDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentFolderId { get; set; }
    public int DocumentCount { get; set; }
    public int SubFolderCount { get; set; }
}

public class DocumentFolderDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentFolderId { get; set; }
    public string? ParentFolderName { get; set; }
    public List<DocumentFolderDto> SubFolders { get; set; } = new();
    public List<DocumentListDto> Documents { get; set; } = new();
    public string? Path { get; set; }
}

public class DocumentTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DocumentCount { get; set; }
    public bool IsActive { get; set; }
}

public class DocumentApprovalDto
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public Guid ApproverId { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateTime? ActionedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DocumentShareDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}
