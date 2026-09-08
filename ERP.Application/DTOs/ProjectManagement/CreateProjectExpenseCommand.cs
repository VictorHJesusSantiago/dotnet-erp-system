using MediatR;

namespace ERP.Application.DTOs.ProjectManagement;

public class CreateProjectExpenseCommand : IRequest<Guid>
{
    public Guid ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime ExpenseDate { get; set; }
    public string IncurredBy { get; set; } = string.Empty;
    public bool IsBillable { get; set; } = true;
}
