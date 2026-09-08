using MediatR;

namespace ERP.Application.DTOs.DocumentManagement;

public class ApproveDocumentCommand : IRequest<Unit>
{
    public Guid DocumentId { get; set; }
    public string ApprovedBy { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}
