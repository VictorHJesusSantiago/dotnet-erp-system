namespace ERP.Infrastructure.Services.Approval;

public interface IApprovalService
{
    Task<string> RequestApprovalAsync(string entityType, Guid entityId, string requestedBy, string? comments = null, CancellationToken cancellationToken = default);
    Task ApproveAsync(string approvalId, string approvedBy, string? comments = null, CancellationToken cancellationToken = default);
    Task RejectAsync(string approvalId, string rejectedBy, string? reason = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApprovalRequest>> GetPendingApprovalsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApprovalRequest>> GetApprovalHistoryAsync(string entityType, Guid entityId, CancellationToken cancellationToken = default);
    Task<bool> RequiresApprovalAsync(string entityType, decimal? amount = null, CancellationToken cancellationToken = default);
}
