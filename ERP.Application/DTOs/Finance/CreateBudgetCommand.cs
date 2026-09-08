using MediatR;

namespace ERP.Application.DTOs.Finance;

public class CreateBudgetCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public Guid? DepartmentId { get; set; }
}
