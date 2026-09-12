using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Approval;

public class ApprovalService : IApprovalService
{
    private readonly ILogger<ApprovalService> _logger;

    public ApprovalService(ILogger<ApprovalService> logger)
    {
        _logger = logger;
    }

    public async Task<string> RequestApprovalAsync(string entityType, Guid entityId, string requestedBy, string? comments = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Requesting approval for {EntityType} {EntityId} by {RequestedBy}", entityType, entityId, requestedBy);
        await Task.CompletedTask;
        return Guid.NewGuid().ToString();
    }

    public async Task ApproveAsync(string approvalId, string approvedBy, string? comments = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Approval {ApprovalId} approved by {ApprovedBy}", approvalId, approvedBy);
        await Task.CompletedTask;
    }

    public async Task RejectAsync(string approvalId, string rejectedBy, string? reason = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Approval {ApprovalId} rejected by {RejectedBy}", approvalId, rejectedBy);
        await Task.CompletedTask;
    }

    public async Task<IReadOnlyList<ApprovalRequest>> GetPendingApprovalsAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult<IReadOnlyList<ApprovalRequest>>(new List<ApprovalRequest>());
    }

    public async Task<IReadOnlyList<ApprovalRequest>> GetApprovalHistoryAsync(string entityType, Guid entityId, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult<IReadOnlyList<ApprovalRequest>>(new List<ApprovalRequest>());
    }

    public async Task<bool> RequiresApprovalAsync(string entityType, decimal? amount = null, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(amount > 10000);
    }
}

public class ApprovalRequest
{
    public string Id { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
