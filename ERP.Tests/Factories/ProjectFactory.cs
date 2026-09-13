using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Tests.Factories;

public static class ProjectFactory
{
    public static Project CreateProject(string code = "PRJ001", string name = "Test Project")
    {
        return new Project
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = "Test project description",
            StartDate = DateTime.UtcNow,
            Budget = 100000,
            Status = ProjectStatus.Planning,
            Priority = ProjectPriority.Medium,
            ProjectManagerId = "manager1"
        };
    }
}
