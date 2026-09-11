using ERP.Domain.Common;
using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Domain.Events;

public class ProjectCreatedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public Project Project { get; }
    public ProjectCreatedEvent(Project project) => Project = project;
}
