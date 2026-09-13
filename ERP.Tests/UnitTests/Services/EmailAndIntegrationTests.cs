using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class EmailTests
{
    [Fact]
    public void EmailMessageDto_Should_Have_Correct_Fields()
    {
        var email = new EmailMessageDto
        {
            Id = Guid.NewGuid(),
            From = "noreply@erp.com",
            To = new List<string> { "user@test.com" },
            Cc = new List<string> { "manager@test.com" },
            Bcc = new List<string>(),
            Subject = "Test Email",
            Body = "This is a test email",
            IsHtml = true,
            Priority = "Normal",
            Status = "Queued",
            CreatedAt = DateTime.UtcNow
        };
        email.Subject.Should().Be("Test Email");
        email.To.Should().HaveCount(1);
    }

    [Fact]
    public void EmailMessageDto_Should_Support_Priorities()
    {
        var priorities = new[] { "Low", "Normal", "High" };
        foreach (var priority in priorities)
        {
            var dto = new EmailMessageDto { Priority = priority };
            dto.Priority.Should().Be(priority);
        }
    }

    [Fact]
    public void EmailMessageDto_Should_Support_Statuses()
    {
        var statuses = new[] { "Queued", "Sending", "Sent", "Failed", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new EmailMessageDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }

    [Fact]
    public void EmailTemplateDto_Should_Have_Correct_Fields()
    {
        var template = new EmailTemplateDto
        {
            Id = Guid.NewGuid(),
            Name = "Welcome Email",
            Subject = "Welcome to {{CompanyName}}",
            Body = "<h1>Welcome {{UserName}}!</h1>",
            Category = "Onboarding",
            IsActive = true,
            Variables = new List<string> { "CompanyName", "UserName" }
        };
        template.Name.Should().Be("Welcome Email");
        template.Variables.Should().HaveCount(2);
    }

    [Fact]
    public void EmailLogDto_Should_Have_Correct_Fields()
    {
        var log = new EmailLogDto
        {
            Id = Guid.NewGuid(),
            MessageId = Guid.NewGuid(),
            From = "noreply@erp.com",
            To = "user@test.com",
            Subject = "Test Email",
            Status = "Sent",
            SentAt = DateTime.UtcNow,
            OpenedAt = DateTime.UtcNow.AddHours(1),
            ClickedAt = null
        };
        log.Status.Should().Be("Sent");
        log.OpenedAt.Should().NotBeNull();
    }
}

public class IntegrationTests
{
    [Fact]
    public void ExternalSystemDto_Should_Have_Correct_Fields()
    {
        var system = new ExternalSystemDto
        {
            Id = Guid.NewGuid(),
            Name = "Salesforce",
            Type = "CRM",
            BaseUrl = "https://api.salesforce.com",
            ApiVersion = "v2.0",
            IsActive = true,
            LastSyncAt = DateTime.UtcNow.AddMinutes(-30),
            SyncStatus = "Success",
            ErrorCount = 0
        };
        system.Name.Should().Be("Salesforce");
        system.SyncStatus.Should().Be("Success");
    }

    [Fact]
    public void ExternalSystemDto_Should_Support_Types()
    {
        var types = new[] { "CRM", "ERP", "Accounting", "Shipping", "Payment", "Custom" };
        foreach (var type in types)
        {
            var dto = new ExternalSystemDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }

    [Fact]
    public void WebhookDto_Should_Have_Correct_Fields()
    {
        var webhook = new WebhookDto
        {
            Id = Guid.NewGuid(),
            Name = "Order Webhook",
            Url = "https://api.example.com/webhooks/orders",
            Events = new List<string> { "order.created", "order.updated", "order.completed" },
            Secret = "webhook_secret_key",
            IsActive = true,
            RetryCount = 3,
            TimeoutSeconds = 30,
            LastTriggeredAt = DateTime.UtcNow.AddHours(-1),
            SuccessRate = 99.5m
        };
        webhook.Name.Should().Be("Order Webhook");
        webhook.Events.Should().HaveCount(3);
    }

    [Fact]
    public void IntegrationLogDto_Should_Have_Correct_Fields()
    {
        var log = new IntegrationLogDto
        {
            Id = Guid.NewGuid(),
            ExternalSystemId = Guid.NewGuid(),
            SystemName = "Salesforce",
            Direction = "Outbound",
            EventType = "CustomerSync",
            Status = "Success",
            RequestUrl = "https://api.salesforce.com/v2.0/customers",
            RequestMethod = "POST",
            ResponseCode = 200,
            RequestBody = "{}",
            ResponseBody = "{}",
            Duration = 250,
            Timestamp = DateTime.UtcNow
        };
        log.Direction.Should().Be("Outbound");
        log.Duration.Should().Be(250);
    }

    [Fact]
    public void IntegrationLogDto_Should_Support_Directions()
    {
        var directions = new[] { "Inbound", "Outbound" };
        foreach (var direction in directions)
        {
            var dto = new IntegrationLogDto { Direction = direction };
            dto.Direction.Should().Be(direction);
        }
    }

    [Fact]
    public void ApiKeyDto_Should_Have_Correct_Fields()
    {
        var apiKey = new ApiKeyDto
        {
            Id = Guid.NewGuid(),
            Name = "Mobile App API Key",
            Key = "ak_live_1234567890abcdef",
            Permissions = new List<string> { "Customers.Read", "Orders.Read" },
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddYears(1),
            LastUsedAt = DateTime.UtcNow.AddHours(-5),
            UsageCount = 15000
        };
        apiKey.Name.Should().Be("Mobile App API Key");
        apiKey.UsageCount.Should().Be(15000);
    }

    [Fact]
    public void SyncConfigurationDto_Should_Have_Correct_Fields()
    {
        var config = new SyncConfigurationDto
        {
            Id = Guid.NewGuid(),
            ExternalSystemId = Guid.NewGuid(),
            EntityTypes = new List<string> { "Customer", "Product", "Order" },
            Direction = "Bidirectional",
            ScheduleCron = "0 */6 * * *",
            IsActive = true,
            LastSyncAt = DateTime.UtcNow.AddHours(-6),
            NextSyncAt = DateTime.UtcNow,
            BatchSize = 100,
            ConflictResolution = "LastWriteWins"
        };
        config.EntityTypes.Should().HaveCount(3);
        config.BatchSize.Should().Be(100);
    }
}
