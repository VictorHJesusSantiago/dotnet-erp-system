using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class GetAuditTrailByUserQuery : IRequest<List<AuditTrailDto>>
{
    public string UserId { get; set; } = string.Empty;
}
