using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class UserManagementTests
{
    [Fact]
    public void UserDto_Should_Have_Correct_Fields()
    {
        var user = new UserDto
        {
            Id = Guid.NewGuid(),
            UserName = "johndoe",
            Email = "john@test.com",
            FirstName = "John",
            LastName = "Doe",
            PhoneNumber = "+1-555-123-4567",
            IsActive = true,
            EmailConfirmed = true,
            LockoutEnabled = false,
            Roles = new List<string> { "Admin", "Manager" },
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow.AddHours(-2)
        };
        user.UserName.Should().Be("johndoe");
        user.Roles.Should().HaveCount(2);
    }

    [Fact]
    public void UserDetailDto_Should_Have_All_Fields()
    {
        var user = new UserDetailDto
        {
            Id = Guid.NewGuid(),
            UserName = "johndoe",
            Email = "john@test.com",
            FirstName = "John",
            LastName = "Doe",
            PhoneNumber = "+1-555-123-4567",
            IsActive = true,
            EmailConfirmed = true,
            TwoFactorEnabled = false,
            LockoutEnabled = false,
            AccessFailedCount = 0,
            Roles = new List<string> { "Admin" },
            Permissions = new List<string> { "Users.View", "Users.Edit", "Reports.View" },
            Departments = new List<string> { "IT" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        user.Permissions.Should().HaveCount(3);
        user.Roles.Should().HaveCount(1);
    }

    [Fact]
    public void RoleDto_Should_Have_Correct_Fields()
    {
        var role = new RoleDto
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            Description = "Administrator role with full access",
            IsDefault = false,
            UserCount = 5,
            Permissions = new List<string> { "All" }
        };
        role.Name.Should().Be("Admin");
        role.UserCount.Should().Be(5);
    }

    [Fact]
    public void RoleDetailDto_Should_Have_All_Fields()
    {
        var role = new RoleDetailDto
        {
            Id = Guid.NewGuid(),
            Name = "Manager",
            Description = "Manager role",
            IsDefault = false,
            UserCount = 15,
            Permissions = new List<string>
            {
                "Employees.View", "Employees.Edit",
                "Reports.View", "Reports.Generate",
                "Projects.View", "Projects.Edit"
            }
        };
        role.Permissions.Should().HaveCount(6);
    }

    [Fact]
    public void PermissionDto_Should_Have_Correct_Fields()
    {
        var permission = new PermissionDto
        {
            Id = Guid.NewGuid(),
            Code = "Employees.View",
            Name = "View Employees",
            Description = "Can view employee records",
            Module = "HR",
            IsSystemPermission = false
        };
        permission.Code.Should().Be("Employees.View");
        permission.Module.Should().Be("HR");
    }

    [Fact]
    public void UserActivityDto_Should_Have_Correct_Fields()
    {
        var activity = new UserActivityDto
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            UserName = "johndoe",
            Action = "Login",
            Module = "Auth",
            Details = "Successful login",
            IpAddress = "192.168.1.1",
            UserAgent = "Mozilla/5.0",
            Timestamp = DateTime.UtcNow
        };
        activity.Action.Should().Be("Login");
        activity.IpAddress.Should().Be("192.168.1.1");
    }
}

public class SettingsTests
{
    [Fact]
    public void CompanySettingDto_Should_Have_Correct_Fields()
    {
        var setting = new CompanySettingDto
        {
            Id = Guid.NewGuid(),
            CompanyName = "Acme Corporation",
            LegalName = "Acme Corporation LLC",
            TaxId = "US-12345678",
            Email = "info@acme.com",
            Phone = "+1-555-123-4567",
            Website = "https://acme.com",
            Address = new AddressDto
            {
                Street = "123 Business Ave",
                City = "Chicago",
                State = "IL",
                ZipCode = "60601",
                Country = "USA"
            },
            Logo = "https://storage.example.com/logos/acme.png",
            Currency = "USD",
            FiscalYearStart = 1,
            Timezone = "America/Chicago"
        };
        setting.CompanyName.Should().Be("Acme Corporation");
        setting.Currency.Should().Be("USD");
    }

    [Fact]
    public void SystemSettingDto_Should_Have_Correct_Fields()
    {
        var setting = new SystemSettingDto
        {
            Id = Guid.NewGuid(),
            Key = "SMTP.Server",
            Value = "smtp.acme.com",
            Category = "Email",
            Description = "SMTP server address",
            DataType = "String",
            IsEncrypted = false,
            IsSystem = true
        };
        setting.Key.Should().Be("SMTP.Server");
        setting.IsSystem.Should().BeTrue();
    }

    [Fact]
    public void SystemSettingDto_Should_Support_Data_Types()
    {
        var types = new[] { "String", "Int", "Decimal", "Boolean", "Date", "Json" };
        foreach (var type in types)
        {
            var dto = new SystemSettingDto { DataType = type };
            dto.DataType.Should().Be(type);
        }
    }

    [Fact]
    public void NotificationSettingDto_Should_Have_Correct_Fields()
    {
        var setting = new NotificationSettingDto
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            EventType = "OrderCreated",
            EmailEnabled = true,
            SmsEnabled = false,
            PushEnabled = true,
            InAppEnabled = true
        };
        setting.EmailEnabled.Should().BeTrue();
        setting.PushEnabled.Should().BeTrue();
    }
}
