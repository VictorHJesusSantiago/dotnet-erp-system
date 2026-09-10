using FluentValidation;

namespace ERP.Application.Validators.Features.DocumentManagement;

public class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    public UploadDocumentCommandValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File name is required")
            .MaximumLength(255).WithMessage("File name must not exceed 255 characters");

        RuleFor(x => x.ContentType)
            .NotEmpty().WithMessage("Content type is required");

        RuleFor(x => x.FileContent)
            .NotEmpty().WithMessage("File content is required")
            .Must(x => x.Length <= 104857600).WithMessage("File size must not exceed 100MB");

        RuleFor(x => x.DocumentTypeId)
            .NotEmpty().WithMessage("Document type is required");

        RuleFor(x => x.FolderId)
            .NotEmpty().WithMessage("Folder is required");
    }
}

public record UploadDocumentCommand(
    string FileName,
    string ContentType,
    byte[] FileContent,
    Guid DocumentTypeId,
    Guid FolderId,
    string? Description,
    List<string>? Tags
) : MediatR.IRequest<Guid>;

public class CreateDocumentFolderCommandValidator : AbstractValidator<CreateDocumentFolderCommand>
{
    public CreateDocumentFolderCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Folder name is required")
            .MaximumLength(100).WithMessage("Folder name must not exceed 100 characters");

        RuleFor(x => x.ParentFolderId)
            .NotEmpty().WithMessage("Parent folder is required");
    }
}

public record CreateDocumentFolderCommand(
    string Name,
    string? Description,
    Guid? ParentFolderId
) : MediatR.IRequest<Guid>;
