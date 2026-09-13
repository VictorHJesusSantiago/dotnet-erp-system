using ERP.Application.Services;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class LeadServiceTests
{
    private readonly Mock<ILeadRepository> _mockRepo;
    private readonly LeadService _service;
    public LeadServiceTests()
    {
        _mockRepo = new Mock<ILeadRepository>();
        _service = new LeadService(_mockRepo.Object);
    }
    [Fact]
    public async Task GetAll_ShouldReturnLeads()
    {
        var leads = new List<Lead> { new() { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe" } };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(leads);
        var result = await _service.GetAllAsync();
        Assert.Single(result);
    }
    [Fact]
    public async Task Convert_ShouldUpdateStatus()
    {
        var lead = new Lead { Id = Guid.NewGuid(), Status = LeadStatus.New };
        _mockRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Lead>())).Returns(Task.CompletedTask);
        await _service.ConvertAsync(lead.Id, null, null);
        Assert.Equal(LeadStatus.Converted, lead.Status);
    }
}
