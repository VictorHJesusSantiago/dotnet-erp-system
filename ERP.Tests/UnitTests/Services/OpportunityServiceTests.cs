using ERP.Application.Services;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class OpportunityServiceTests
{
    private readonly Mock<IOpportunityRepository> _mockRepo;
    private readonly OpportunityService _service;
    public OpportunityServiceTests()
    {
        _mockRepo = new Mock<IOpportunityRepository>();
        _service = new OpportunityService(_mockRepo.Object);
    }
    [Fact]
    public async Task Win_ShouldUpdateStatus()
    {
        var opp = new Opportunity { Id = Guid.NewGuid(), Status = OpportunityStatus.Open };
        _mockRepo.Setup(r => r.GetByIdAsync(opp.Id)).ReturnsAsync(opp);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Opportunity>())).Returns(Task.CompletedTask);
        await _service.WinAsync(opp.Id, 50000);
        Assert.Equal(OpportunityStatus.Won, opp.Status);
        Assert.Equal(50000, opp.ActualRevenue);
    }
    [Fact]
    public async Task Lose_ShouldUpdateStatus()
    {
        var opp = new Opportunity { Id = Guid.NewGuid(), Status = OpportunityStatus.Open };
        _mockRepo.Setup(r => r.GetByIdAsync(opp.Id)).ReturnsAsync(opp);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Opportunity>())).Returns(Task.CompletedTask);
        await _service.LoseAsync(opp.Id, "Price too high");
        Assert.Equal(OpportunityStatus.Lost, opp.Status);
    }
}
