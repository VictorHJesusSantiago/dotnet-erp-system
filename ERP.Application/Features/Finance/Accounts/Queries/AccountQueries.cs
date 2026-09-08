using ERP.Application.DTOs.Finance;
using MediatR;

namespace ERP.Application.Features.Finance.Accounts.Queries;

public record GetAccountsQuery(
    string? AccountType = null,
    string? SearchTerm = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<AccountListDto>>;

public record GetAccountByIdQuery(Guid Id) : IRequest<AccountDetailDto>;

public record GetAccountByCodeQuery(string Code) : IRequest<AccountDetailDto>;

public record GetAccountTreeQuery() : IRequest<IReadOnlyList<AccountListDto>>;

public record GetAccountBalanceQuery(Guid Id, DateTime? AsOfDate = null) : IRequest<decimal>;

public record GetAccountBalancesQuery(DateTime? AsOfDate = null) : IRequest<IReadOnlyList<AccountListDto>>;

public record ExportAccountsQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public record GetTrialBalanceQuery(DateTime? AsOfDate = null) : IRequest<TrialBalanceDto>;

public class TrialBalanceDto
{
    public DateTime AsOfDate { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public bool IsBalanced => Math.Abs(TotalDebit - TotalCredit) < 0.01m;
    public List<AccountListDto> Accounts { get; set; } = new();
}
