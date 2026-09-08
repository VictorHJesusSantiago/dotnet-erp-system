using MediatR;

namespace ERP.Application.Features.DocumentManagement.Documents.Commands;

public record UploadDocumentCommand(
    string FileName,
    string ContentType,
    byte[] FileContent,
    Guid DocumentTypeId,
    Guid FolderId,
    string? Description,
    List<string>? Tags
) : IRequest<Guid>;

public record UpdateDocumentCommand(
    Guid Id,
    string? Description,
    List<string>? Tags
) : IRequest<Unit>;

public record DeleteDocumentCommand(Guid Id) : IRequest<Unit>;

public record CreateNewVersionCommand(
    Guid DocumentId,
    byte[] FileContent,
    string? ChangeNotes
) : IRequest<Guid>;

public record MoveDocumentCommand(Guid DocumentId, Guid NewFolderId) : IRequest<Unit>;

public record CopyDocumentCommand(Guid DocumentId, Guid NewFolderId) : IRequest<Unit>;

public record CreateDocumentFolderCommand(
    string Name,
    string? Description,
    Guid? ParentFolderId
) : IRequest<Guid>;

public record UpdateDocumentFolderCommand(
    Guid Id,
    string Name,
    string? Description
) : IRequest<Unit>;

public record DeleteDocumentFolderCommand(Guid Id) : IRequest<Unit>;

public record RequestDocumentApprovalCommand(
    Guid DocumentId,
    List<Guid> ApproverIds,
    string? Comments
) : IRequest<Guid>;

public record ApproveDocumentCommand(
    Guid ApprovalId,
    string? Comments
) : IRequest<Unit>;

public record RejectDocumentCommand(
    Guid ApprovalId,
    string Reason
) : IRequest<Unit>;

public record ArchiveDocumentCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record RestoreDocumentCommand(Guid Id) : IRequest<Unit>;

public record ShareDocumentCommand(
    Guid DocumentId,
    Guid UserId,
    string Permission,
    DateTime? ExpiresAt
) : IRequest<Unit>;

public record RevokeDocumentShareCommand(Guid DocumentId, Guid UserId) : IRequest<Unit>;
