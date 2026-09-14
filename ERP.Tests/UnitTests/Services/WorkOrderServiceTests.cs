using ERP.Application.Services;
using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class WorkOrderServiceTests
{
    private readonly Mock<IWorkOrderRepository> _mockRepo;
    private readonly WorkOrderService _service;
    public WorkOrderServiceTests()
    {
        _mockRepo = new Mock<IWorkOrderRepository>();
        _service = new WorkOrderService(_mockRepo.Object);
    }
    [Fact]
    public async Task Start_ShouldUpdateStatus()
    {
        var wo = new WorkOrder { Id = Guid.NewGuid(), Status = WorkOrderStatus.Draft };
        _mockRepo.Setup(r => r.GetByIdAsync(wo.Id)).ReturnsAsync(wo);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<WorkOrder>())).Returns(Task.CompletedTask);
        await _service.StartAsync(wo.Id);
        Assert.Equal(WorkOrderStatus.InProgress, wo.Status);
    }
    [Fact]
    public async Task Complete_ShouldUpdateStatus()
    {
        var wo = new WorkOrder { Id = Guid.NewGuid(), Status = WorkOrderStatus.InProgress };
        _mockRepo.Setup(r => r.GetByIdAsync(wo.Id)).ReturnsAsync(wo);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<WorkOrder>())).Returns(Task.CompletedTask);
        await _service.CompleteAsync(wo.Id);
        Assert.Equal(WorkOrderStatus.Completed, wo.Status);
    }
}
