using MediatR;

namespace ERP.Application.Features.Finance.Budgets.Commands;

public record CreateBudgetCommand(
    string Name,
    string? Description,
    int FiscalYear,
    DateTime StartDate,
    DateTime EndDate,
    List<BudgetLineCommand> Lines
) : IRequest<Guid>;

public record UpdateBudgetCommand(
    Guid Id,
    string Name,
    string? Description,
    List<BudgetLineCommand> Lines
) : IRequest<Unit>;

public record DeleteBudgetCommand(Guid Id) : IRequest<Unit>;

public record ApproveBudgetCommand(Guid Id, string? Comments) : IRequest<Unit>;

public record RejectBudgetCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record CloseBudgetCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record BudgetLineCommand(
    Guid AccountId,
    decimal BudgetAmount,
    string? Notes
);
