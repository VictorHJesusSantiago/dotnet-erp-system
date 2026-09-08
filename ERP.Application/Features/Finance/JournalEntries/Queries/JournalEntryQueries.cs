using MediatR;

namespace ERP.Application.Features.Finance.JournalEntries.Queries;

public record GetJournalEntriesQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    Guid? AccountId = null,
    string? Status = null,
    string? SearchTerm = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<JournalEntryListDto>>;

public record GetJournalEntryByIdQuery(Guid Id) : IRequest<JournalEntryDetailDto>;

public record GetJournalEntryByNumberQuery(string EntryNumber) : IRequest<JournalEntryDetailDto>;

public record GetGeneralLedgerQuery(
    Guid? AccountId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<LedgerEntryDto>>;

public record GetAccountStatementQuery(
    Guid AccountId,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<AccountStatementDto>;

public record ExportJournalEntriesQuery(
    string Format,
    List<string>? Columns = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null
) : IRequest<byte[]>;

public class LedgerEntryDto
{
    public Guid Id { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? JournalEntryNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal RunningBalance { get; set; }
    public string? Reference { get; set; }
    public string? AccountCode { get; set; }
    public string? AccountName { get; set; }
}

public class AccountStatementDto
{
    public Guid AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal ClosingBalance { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public List<LedgerEntryDto> Entries { get; set; } = new();
}
