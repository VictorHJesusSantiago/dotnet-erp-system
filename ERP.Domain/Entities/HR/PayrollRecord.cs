using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class PayrollRecord : BaseEntity, IAuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public string PayPeriod { get; set; } = string.Empty;
    public DateTime PayDate { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Bonuses { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal GrossPay { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal InsuranceDeduction { get; set; }
    public decimal LoanDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }
    public PayrollStatus Status { get; set; }
    public string? Notes { get; set; }
    public bool IsProcessed { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

public enum PayrollStatus
{
    Draft,
    Calculated,
    Approved,
    Paid,
    Cancelled
}
