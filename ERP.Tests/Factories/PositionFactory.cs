using ERP.Domain.Entities.HR;

namespace ERP.Tests.Factories;

public static class PositionFactory
{
    public static Position CreatePosition(string code = "POS001", string title = "Software Engineer")
    {
        return new Position
        {
            Id = Guid.NewGuid(),
            Code = code,
            Title = title,
            Description = $"Test {title} position",
            DepartmentId = Guid.NewGuid(),
            MinSalary = 50000,
            MaxSalary = 100000,
            IsActive = true
        };
    }
}
