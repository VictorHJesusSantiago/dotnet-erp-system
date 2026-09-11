using ERP.Domain.Common;
using ERP.Domain.Entities.HR;

namespace ERP.Domain.Events;

public class EmployeeTerminatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Employee Employee { get; }
    public string? Reason { get; }
    public EmployeeTerminatedEvent(Employee employee, string? reason = null)
    {
        Employee = employee;
        Reason = reason;
    }
}
