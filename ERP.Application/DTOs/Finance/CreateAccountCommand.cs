using ERP.Domain.Entities.Finance;
using MediatR;

namespace ERP.Application.DTOs.Finance;

public class CreateAccountCommand : IRequest<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountSubType SubType { get; set; }
    public Guid? ParentAccountId { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal OpeningBalance { get; set; }
}
