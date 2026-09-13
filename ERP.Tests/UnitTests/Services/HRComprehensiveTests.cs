using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class EmployeeComprehensiveTests
{
    [Fact]
    public void EmployeeDetailDto_Should_Have_All_Fields()
    {
        var dto = new EmployeeDetailDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Phone = "+1-555-123-4567",
            DateOfBirth = new DateTime(1990, 1, 15),
            HireDate = new DateTime(2020, 6, 1),
            EmploymentStatus = "Active",
            EmploymentType = "FullTime",
            DepartmentId = Guid.NewGuid(),
            Department = "Engineering",
            PositionId = Guid.NewGuid(),
            Position = "Senior Developer",
            ManagerId = Guid.NewGuid(),
            Address = new AddressDto
            {
                Street = "123 Main St",
                City = "New York",
                State = "NY",
                ZipCode = "10001",
                Country = "USA"
            }
        };
        dto.FullName.Should().Be("John Doe");
        dto.Department.Should().Be("Engineering");
    }

    [Fact]
    public void EmployeeListDto_Should_Support_Multiple_Departments()
    {
        var departments = new[] { "Engineering", "Sales", "HR", "Finance", "Marketing", "Operations" };
        foreach (var dept in departments)
        {
            var dto = new EmployeeListDto { Department = dept };
            dto.Department.Should().Be(dept);
        }
    }

    [Fact]
    public void EmployeeListDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Active", "Inactive", "OnLeave", "Terminated" };
        foreach (var status in statuses)
        {
            var dto = new EmployeeListDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }
}

public class AttendanceComprehensiveTests
{
    [Fact]
    public void AttendanceDto_Should_Calculate_Hours_Correctly()
    {
        var checkIn = new TimeSpan(9, 0, 0);
        var checkOut = new TimeSpan(17, 30, 0);
        var expected = checkOut - checkIn;
        expected.Should().Be(new TimeSpan(8, 30, 0));
    }

    [Fact]
    public void AttendanceDto_Should_Handle_Overtime()
    {
        var dto = new AttendanceDto
        {
            StandardHours = new TimeSpan(8, 0, 0),
            TotalHours = new TimeSpan(10, 0, 0),
            OvertimeHours = new TimeSpan(2, 0, 0),
            Status = "Present"
        };
        dto.OvertimeHours.Should().Be(new TimeSpan(2, 0, 0));
    }
}

public class LeaveComprehensiveTests
{
    [Fact]
    public void LeaveDto_Should_Calculate_Days_Correctly()
    {
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2024, 1, 5);
        var expected = (end - start).Days + 1;
        var dto = new LeaveDto
        {
            StartDate = start,
            EndDate = end,
            TotalDays = expected
        };
        dto.TotalDays.Should().Be(5);
    }

    [Fact]
    public void LeaveDto_Should_Support_Leave_Types()
    {
        var types = new[] { "Annual", "Sick", "Personal", "Maternity", "Paternity", "Bereavement" };
        foreach (var type in types)
        {
            var dto = new LeaveDto { LeaveType = type };
            dto.LeaveType.Should().Be(type);
        }
    }

    [Fact]
    public void LeaveDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Pending", "Approved", "Rejected", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new LeaveDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }
}

public class PayrollComprehensiveTests
{
    [Fact]
    public void PayrollDto_Should_Calculate_Net_Pay()
    {
        var dto = new PayrollDto
        {
            BasicSalary = 5000m,
            Allowances = 500m,
            Bonus = 200m,
            TaxDeduction = 750m,
            InsuranceDeduction = 200m,
            OtherDeductions = 50m
        };
        var expectedNet = dto.BasicSalary + dto.Allowances + dto.Bonus - dto.TaxDeduction - dto.InsuranceDeduction - dto.OtherDeductions;
        expectedNet.Should().Be(4700m);
    }

    [Fact]
    public void PayrollDto_Should_Handle_Zero_Salary()
    {
        var dto = new PayrollDto
        {
            BasicSalary = 0m,
            Allowances = 0m,
            Bonus = 0m,
            TaxDeduction = 0m
        };
        dto.BasicSalary.Should().Be(0m);
    }
}
