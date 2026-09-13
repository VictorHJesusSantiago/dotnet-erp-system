using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class SearchFilterTests
{
    [Fact]
    public void SearchFilterDto_Should_Have_Correct_Fields()
    {
        var filter = new SearchFilterDto
        {
            Keyword = "test",
            PageSize = 25,
            PageNumber = 1,
            SortBy = "CreatedAt",
            SortDirection = "desc"
        };
        filter.Keyword.Should().Be("test");
        filter.SortDirection.Should().Be("desc");
    }

    [Fact]
    public void SearchFilterDto_Should_Handle_Empty_Keyword()
    {
        var filter = new SearchFilterDto { Keyword = "" };
        filter.Keyword.Should().BeEmpty();
    }

    [Fact]
    public void SearchFilterDto_Should_Handle_Null_Keyword()
    {
        var filter = new SearchFilterDto { Keyword = null };
        filter.Keyword.Should().BeNull();
    }
}

public class DropdownOptionTests
{
    [Fact]
    public void DropdownOptionDto_Should_Have_Correct_Fields()
    {
        var option = new DropdownOptionDto
        {
            Value = "engineering",
            Label = "Engineering",
            Group = "Departments",
            IsDisabled = false
        };
        option.Value.Should().Be("engineering");
        option.Group.Should().Be("Departments");
    }

    [Fact]
    public void DropdownOptionDto_Should_Support_Disabled_Options()
    {
        var option = new DropdownOptionDto { Value = "archived", Label = "Archived", IsDisabled = true };
        option.IsDisabled.Should().BeTrue();
    }
}

public class KeyValueTests
{
    [Fact]
    public void KeyValueDto_Should_Have_Correct_Fields()
    {
        var kv = new KeyValueDto
        {
            Key = "currency",
            Value = "USD"
        };
        kv.Key.Should().Be("currency");
        kv.Value.Should().Be("USD");
    }

    [Fact]
    public void KeyValueDto_Should_Handle_Empty_Values()
    {
        var kv = new KeyValueDto { Key = "empty", Value = "" };
        kv.Value.Should().BeEmpty();
    }
}

public class DateRangeDtoExtendedTests
{
    [Fact]
    public void DateRangeDto_Should_Handle_This_Week()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);
        var dto = new DateRangeDto { StartDate = startOfWeek, EndDate = endOfWeek };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }

    [Fact]
    public void DateRangeDto_Should_Handle_This_Month()
    {
        var today = DateTime.UtcNow.Date;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
        var dto = new DateRangeDto { StartDate = startOfMonth, EndDate = endOfMonth };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }

    [Fact]
    public void DateRangeDto_Should_Handle_This_Year()
    {
        var today = DateTime.UtcNow.Date;
        var startOfYear = new DateTime(today.Year, 1, 1);
        var endOfYear = new DateTime(today.Year, 12, 31);
        var dto = new DateRangeDto { StartDate = startOfYear, EndDate = endOfYear };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }
}

public class ImportResultExtendedTests
{
    [Fact]
    public void ImportResult_Should_Handle_All_Success()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 100,
            ErrorCount = 0,
            Errors = new List<ImportError>()
        };
        result.ErrorCount.Should().Be(0);
    }

    [Fact]
    public void ImportResult_Should_Handle_All_Failures()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 0,
            ErrorCount = 100,
            Errors = Enumerable.Range(1, 100).Select(i => new ImportError { RowNumber = i, Message = $"Error at row {i}" }).ToList()
        };
        result.Errors.Should().HaveCount(100);
    }
}

public class AuditLogExtendedTests
{
    [Fact]
    public void AuditLogDto_Should_Have_Correct_Fields()
    {
        var log = new AuditLogDto
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            UserName = "johndoe",
            Action = "Create",
            EntityType = "Employee",
            EntityId = Guid.NewGuid(),
            OldValues = new Dictionary<string, object>(),
            NewValues = new Dictionary<string, object> { { "FirstName", "John" }, { "LastName", "Doe" } },
            IpAddress = "192.168.1.1",
            UserAgent = "Mozilla/5.0",
            Timestamp = DateTime.UtcNow
        };
        log.Action.Should().Be("Create");
        log.NewValues.Should().ContainKey("FirstName");
    }

    [Fact]
    public void AuditLogDto_Should_Support_Actions()
    {
        var actions = new[] { "Create", "Update", "Delete", "View", "Export", "Import" };
        foreach (var action in actions)
        {
            var dto = new AuditLogDto { Action = action };
            dto.Action.Should().Be(action);
        }
    }
}

public class NotificationSettingExtendedTests
{
    [Fact]
    public void NotificationSettingDto_Should_Support_Event_Types()
    {
        var events = new[] { "OrderCreated", "OrderShipped", "PaymentReceived", "LowStock", "LeaveRequested", "TaskAssigned" };
        foreach (var evt in events)
        {
            var dto = new NotificationSettingDto { EventType = evt };
            dto.EventType.Should().Be(evt);
        }
    }

    [Fact]
    public void NotificationSettingDto_Should_Handle_All_Disabled()
    {
        var dto = new NotificationSettingDto
        {
            EmailEnabled = false,
            SmsEnabled = false,
            PushEnabled = false,
            InAppEnabled = false
        };
        dto.EmailEnabled.Should().BeFalse();
        dto.PushEnabled.Should().BeFalse();
    }
}
