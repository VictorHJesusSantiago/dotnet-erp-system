using ERP.Application.DTOs.UserManagement;
using MediatR;

namespace ERP.Application.DTOs.UserManagement;

public class GetAuditTrailByEntityQuery : IRequest<List<AuditTrailDto>>
{
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
}
