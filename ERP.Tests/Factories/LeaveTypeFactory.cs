using ERP.Domain.Entities.HR;

namespace ERP.Tests.Factories;

public static class LeaveTypeFactory
{
    public static LeaveType CreateLeaveType(string name = "Annual Leave")
    {
        return new LeaveType
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name}",
            DefaultDays = 20,
            IsPaid = true,
            IsActive = true
        };
    }
}
