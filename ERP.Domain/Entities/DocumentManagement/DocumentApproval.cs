using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class DocumentApproval : BaseEntity, IAuditableEntity
{
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    public int StepOrder { get; set; }
    public string ApproverId { get; set; } = string.Empty;
    public string ApproverName { get; set; } = string.Empty;
    public ApprovalStatus Status { get; set; }
    public DateTime? ActionDate { get; set; }
    public string Comments { get; set; } = string.Empty;
    public bool IsRequired { get; set; } = true;
    public Guid? DocumentTemplateId { get; set; }
}

public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected,
    Skipped
}
