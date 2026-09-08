using ERP.Application.DTOs.Finance;
using MediatR;

namespace ERP.Application.Features.Finance.Accounts.Commands;

public record CreateAccountCommand(
    string Code,
    string Name,
    string AccountType,
    Guid? ParentAccountId,
    string? Description,
    string Currency,
    bool AllowManualEntry
) : IRequest<Guid>;

public record UpdateAccountCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid? ParentAccountId,
    bool AllowManualEntry
) : IRequest<Unit>;

public record DeleteAccountCommand(Guid Id) : IRequest<Unit>;

public record CloseAccountCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ReopenAccountCommand(Guid Id) : IRequest<Unit>;

public record BulkCreateAccountsCommand(List<CreateAccountCommand> Accounts) : IRequest<List<Guid>>;
