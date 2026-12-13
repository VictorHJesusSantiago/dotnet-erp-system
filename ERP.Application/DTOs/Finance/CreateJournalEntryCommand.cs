using MediatR;

namespace ERP.Application.DTOs.Finance;

public class CreateJournalEntryCommand : IRequest<Guid>
{
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string Currency { get; set; } = "USD";
    public List<CreateJournalEntryLineRequest> Lines { get; set; } = new();
}

public class CreateJournalEntryLineRequest
{
    public Guid AccountId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? CostCenter { get; set; }
}
