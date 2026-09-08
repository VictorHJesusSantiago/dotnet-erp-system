using MediatR;

namespace ERP.Application.DTOs.HR;

public class CreatePayrollCommand : IRequest<Guid>
{
    public Guid EmployeeId { get; set; }
    public string PayPeriod { get; set; } = string.Empty;
    public DateTime PayDate { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Bonuses { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal InsuranceDeduction { get; set; }
    public decimal LoanDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
}
