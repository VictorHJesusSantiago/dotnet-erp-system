using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreateBenefitCommand : IRequest<Guid>
{
    public Guid EmployeeId { get; set; }
    public Guid BenefitTypeId { get; set; }
    public decimal EmployeeContribution { get; set; }
    public decimal EmployerContribution { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? PolicyNumber { get; set; }
    public string? Provider { get; set; }
}
