using ERP.Application.Services;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ReportServiceTests
{
    private readonly Mock<IReportRepository> _mockRepo;
    private readonly ReportService _service;
    public ReportServiceTests()
    {
        _mockRepo = new Mock<IReportRepository>();
        _service = new ReportService(_mockRepo.Object);
    }
    [Fact]
    public async Task GetAll_ShouldReturnReports()
    {
        var reports = new List<Report> { new() { Id = Guid.NewGuid(), Name = "Test Report" } };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(reports);
        var result = await _service.GetAllAsync();
        Assert.Single(result);
    }
}
