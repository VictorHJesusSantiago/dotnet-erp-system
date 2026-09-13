using ERP.Domain.Entities.HR;

namespace ERP.Tests.Factories;

public static class DepartmentFactory
{
    public static Department CreateDepartment(string code = "DEPT001", string name = "Engineering")
    {
        return new Department
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = $"Test {name} department",
            IsActive = true
        };
    }
}
