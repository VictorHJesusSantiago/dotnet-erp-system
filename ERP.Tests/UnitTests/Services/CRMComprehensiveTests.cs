using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class LeadTests
{
    [Fact]
    public void LeadDto_Should_Have_Correct_Fields()
    {
        var lead = new LeadDto
        {
            Id = Guid.NewGuid(),
            LeadCode = "LEAD001",
            CompanyName = "Acme Corp",
            ContactName = "John Smith",
            Email = "john@acme.com",
            Phone = "+1-555-123-4567",
            Source = "Website",
            Status = "New",
            Priority = "High",
            EstimatedValue = 50000m,
            AssignedToName = "Jane Doe",
            CreatedAt = DateTime.UtcNow
        };
        lead.LeadCode.Should().Be("LEAD001");
        lead.EstimatedValue.Should().Be(50000m);
    }

    [Fact]
    public void LeadDto_Should_Support_Lead_Sources()
    {
        var sources = new[] { "Website", "Referral", "Cold Call", "Trade Show", "Social Media", "Advertisement" };
        foreach (var source in sources)
        {
            var dto = new LeadDto { Source = source };
            dto.Source.Should().Be(source);
        }
    }

    [Fact]
    public void LeadDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "New", "Contacted", "Qualified", "Unqualified", "Converted", "Lost" };
        foreach (var status in statuses)
        {
            var dto = new LeadDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }

    [Fact]
    public void LeadDetailDto_Should_Have_All_Fields()
    {
        var lead = new LeadDetailDto
        {
            Id = Guid.NewGuid(),
            LeadCode = "LEAD001",
            CompanyName = "Acme Corp",
            ContactName = "John Smith",
            Email = "john@acme.com",
            Phone = "+1-555-123-4567",
            Website = "https://acme.com",
            Industry = "Manufacturing",
            EmployeeCount = 500,
            AnnualRevenue = 50000000m,
            Source = "Referral",
            Status = "Qualified",
            Priority = "High",
            EstimatedValue = 75000m,
            Probability = 60m,
            ExpectedCloseDate = DateTime.UtcNow.AddMonths(3),
            Description = "Looking for ERP solution",
            Activities = new List<ActivityDto>(),
            Notes = new List<NoteDto>()
        };
        lead.AnnualRevenue.Should().Be(50000000m);
        lead.Probability.Should().Be(60m);
    }
}

public class OpportunityTests
{
    [Fact]
    public void OpportunityDto_Should_Have_Correct_Fields()
    {
        var opp = new OpportunityDto
        {
            Id = Guid.NewGuid(),
            OpportunityCode = "OPP001",
            Name = "ERP Implementation",
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            Stage = "Proposal",
            Amount = 150000m,
            Probability = 70m,
            ExpectedCloseDate = DateTime.UtcNow.AddMonths(2),
            AssignedToName = "Jane Doe",
            LeadId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow
        };
        opp.Amount.Should().Be(150000m);
        opp.Stage.Should().Be("Proposal");
    }

    [Fact]
    public void OpportunityDto_Should_Support_Pipeline_Stages()
    {
        var stages = new[] { "Prospecting", "Qualification", "Proposal", "Negotiation", "ClosedWon", "ClosedLost" };
        foreach (var stage in stages)
        {
            var dto = new OpportunityDto { Stage = stage };
            dto.Stage.Should().Be(stage);
        }
    }

    [Fact]
    public void OpportunityDetailDto_Should_Have_All_Fields()
    {
        var opp = new OpportunityDetailDto
        {
            Id = Guid.NewGuid(),
            OpportunityCode = "OPP001",
            Name = "ERP Implementation",
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            Stage = "Negotiation",
            Amount = 200000m,
            Probability = 80m,
            ExpectedCloseDate = DateTime.UtcNow.AddMonths(1),
            Description = "Full ERP implementation",
            Activities = new List<ActivityDto>(),
            Notes = new List<NoteDto>()
        };
        opp.Probability.Should().Be(80m);
    }
}

public class ActivityTests
{
    [Fact]
    public void ActivityDto_Should_Have_Correct_Fields()
    {
        var activity = new ActivityDto
        {
            Id = Guid.NewGuid(),
            Subject = "Follow up call",
            Type = "Call",
            Status = "Completed",
            Priority = "High",
            DueDate = DateTime.UtcNow,
            AssignedToName = "John Doe",
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            LeadId = Guid.NewGuid(),
            OpportunityId = Guid.NewGuid(),
            Description = "Discussed requirements"
        };
        activity.Subject.Should().Be("Follow up call");
        activity.Type.Should().Be("Call");
    }

    [Fact]
    public void ActivityDto_Should_Support_Activity_Types()
    {
        var types = new[] { "Call", "Email", "Meeting", "Task", "Note", "FollowUp" };
        foreach (var type in types)
        {
            var dto = new ActivityDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }

    [Fact]
    public void ActivityDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "NotStarted", "InProgress", "Completed", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new ActivityDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }
}

public class CampaignTests
{
    [Fact]
    public void CampaignDto_Should_Have_Correct_Fields()
    {
        var campaign = new CampaignDto
        {
            Id = Guid.NewGuid(),
            Name = "Summer Sale 2024",
            Type = "Email",
            Status = "Active",
            StartDate = new DateTime(2024, 6, 1),
            EndDate = new DateTime(2024, 8, 31),
            Budget = 25000m,
            ActualCost = 18000m,
            ExpectedRevenue = 150000m,
            ActualRevenue = 120000m,
            TargetAudience = "Existing Customers",
            Description = "Summer promotional campaign"
        };
        campaign.Name.Should().Be("Summer Sale 2024");
        campaign.Budget.Should().Be(25000m);
    }

    [Fact]
    public void CampaignDto_Should_Support_Campaign_Types()
    {
        var types = new[] { "Email", "SocialMedia", "Webinar", "TradeShow", "DirectMail", "Advertisement" };
        foreach (var type in types)
        {
            var dto = new CampaignDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }
}

public class PipelineTests
{
    [Fact]
    public void PipelineDto_Should_Have_Correct_Fields()
    {
        var pipeline = new PipelineDto
        {
            Stages = new List<PipelineStageDto>
            {
                new PipelineStageDto { Name = "Prospecting", Count = 15, Value = 250000m },
                new PipelineStageDto { Name = "Qualification", Count = 10, Value = 180000m },
                new PipelineStageDto { Name = "Proposal", Count = 5, Value = 120000m },
                new PipelineStageDto { Name = "Negotiation", Count = 3, Value = 90000m },
                new PipelineStageDto { Name = "ClosedWon", Count = 8, Value = 350000m }
            },
            TotalValue = 990000m,
            TotalOpportunities = 41
        };
        pipeline.Stages.Should().HaveCount(5);
        pipeline.TotalValue.Should().Be(990000m);
    }

    [Fact]
    public void PipelineStageDto_Should_Have_Correct_Fields()
    {
        var stage = new PipelineStageDto
        {
            Name = "Proposal",
            Count = 5,
            Value = 120000m,
            AverageAge = 15,
            WinRate = 65m
        };
        stage.WinRate.Should().Be(65m);
    }
}

public class NoteTests
{
    [Fact]
    public void NoteDto_Should_Have_Correct_Fields()
    {
        var note = new NoteDto
        {
            Id = Guid.NewGuid(),
            Content = "Customer is interested in the premium package",
            AuthorName = "John Doe",
            CreatedAt = DateTime.UtcNow,
            EntityType = "Lead",
            EntityId = Guid.NewGuid()
        };
        note.Content.Should().NotBeEmpty();
        note.AuthorName.Should().Be("John Doe");
    }
}
