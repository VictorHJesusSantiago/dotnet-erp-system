namespace ERP.Domain.Enums;

public enum EmploymentStatus
{
    Active,
    Inactive,
    OnLeave,
    Terminated,
    Suspended,
    Probation,
    Retired,
    Resigned
}

public enum EmploymentType
{
    FullTime,
    PartTime,
    Contract,
    Intern,
    Temporary,
    Freelance,
    Consultant
}

public enum LeaveStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled,
    Completed,
    InProgress
}

public enum AttendanceStatus
{
    Present,
    Absent,
    Late,
    HalfDay,
    OnLeave,
    Holiday,
    Weekend,
    WorkFromHome
}

public enum PayrollStatus
{
    Draft,
    Calculated,
    Reviewed,
    Approved,
    Paid,
    Cancelled
}

public enum PaymentMethod
{
    BankTransfer,
    Cash,
    Check,
    MobilePayment,
    PayPal,
    Other
}
