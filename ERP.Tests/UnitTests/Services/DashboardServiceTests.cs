using ERP.Application.Services;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class DashboardServiceTests
{
    private readonly Mock<IDashboardRepository> _mockRepo;
    private readonly DashboardService _service;
    public DashboardServiceTests()
    {
        _mockRepo = new Mock<IDashboardRepository>();
        _service = new DashboardService(_mockRepo.Object);
    }
    [Fact]
    public async Task GetDefault_ShouldReturnDashboard()
    {
        var dashboard = new Dashboard { Id = Guid.NewGuid(), Name = "Default", IsDefault = true };
        _mockRepo.Setup(r => r.GetDefaultDashboardAsync()).ReturnsAsync(dashboard);
        var result = await _service.GetDefaultDashboardAsync();
        Assert.NotNull(result);
    }
}
