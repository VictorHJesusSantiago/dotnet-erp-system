namespace ERP.Application.DTOs.HR;

public class PayrollDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string PayPeriod { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }
    public string Status { get; set; } = string.Empty;
}
