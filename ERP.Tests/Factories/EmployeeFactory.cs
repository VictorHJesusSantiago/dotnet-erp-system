using ERP.Domain.Entities.HR;

namespace ERP.Tests.Factories;

public static class EmployeeFactory
{
    public static Employee CreateEmployee(string code = "EMP001", string firstName = "John", string lastName = "Doe")
    {
        return new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = code,
            FirstName = firstName,
            LastName = lastName,
            Email = $"{firstName.ToLower()}.{lastName.ToLower()}@test.com",
            PhoneNumber = "1234567890",
            DateOfBirth = new DateTime(1990, 1, 1),
            HireDate = DateTime.Today,
            Gender = "Male",
            DepartmentId = Guid.NewGuid(),
            PositionId = Guid.NewGuid(),
            Status = EmployeeStatus.Active
        };
    }
    public static List<Employee> CreateEmployees(int count)
    {
        var employees = new List<Employee>();
        for (int i = 1; i <= count; i++)
            employees.Add(CreateEmployee($"EMP{i:D3}", $"Employee{i}", "Test"));
        return employees;
    }
}
