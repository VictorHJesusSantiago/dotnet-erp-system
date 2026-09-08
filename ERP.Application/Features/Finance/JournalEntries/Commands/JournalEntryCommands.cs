using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Features.Finance.JournalEntries.Commands;

public record CreateJournalEntryCommand(
    DateTime EntryDate,
    string Description,
    string? Reference,
    string? Memo,
    List<JournalEntryLineCommand> Lines
) : IRequest<Guid>;

public record UpdateJournalEntryCommand(
    Guid Id,
    DateTime EntryDate,
    string Description,
    string? Reference,
    string? Memo,
    List<JournalEntryLineCommand> Lines
) : IRequest<Unit>;

public record DeleteJournalEntryCommand(Guid Id) : IRequest<Unit>;

public record ApproveJournalEntryCommand(Guid Id, string? Comments) : IRequest<Unit>;

public record PostJournalEntryCommand(Guid Id) : IRequest<Unit>;

public record ReverseJournalEntryCommand(Guid Id, string Reason) : IRequest<Guid>;

public record CancelJournalEntryCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record CreateRecurringJournalEntryCommand(
    string TemplateName,
    DateTime StartDate,
    DateTime? EndDate,
    string Frequency,
    List<JournalEntryLineCommand> Lines
) : IRequest<Guid>;

public record JournalEntryLineCommand(
    Guid AccountId,
    string Description,
    decimal DebitAmount,
    decimal CreditAmount,
    string? Reference
);
