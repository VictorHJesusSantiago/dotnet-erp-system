using ERP.Domain.Entities.Reporting;

namespace ERP.Tests.Factories;

public static class DashboardFactory
{
    public static Dashboard CreateDashboard(string name = "Test Dashboard")
    {
        return new Dashboard
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name}",
            IsDefault = false,
            IsPublic = true,
            Status = DashboardStatus.Active
        };
    }
}
