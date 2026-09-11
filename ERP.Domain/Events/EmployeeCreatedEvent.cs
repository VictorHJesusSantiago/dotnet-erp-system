using ERP.Domain.Common;
using ERP.Domain.Entities.HR;

namespace ERP.Domain.Events;

public class EmployeeCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Employee Employee { get; }
    public EmployeeCreatedEvent(Employee employee) => Employee = employee;
}
