using ERP.Application.Services;
using ERP.Domain.Entities.Notification;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class NotificationServiceTests
{
    private readonly Mock<INotificationRepository> _mockRepo;
    private readonly NotificationService _service;
    public NotificationServiceTests()
    {
        _mockRepo = new Mock<INotificationRepository>();
        _service = new NotificationService(_mockRepo.Object);
    }
    [Fact]
    public async Task SendNotification_ShouldCreateNotification()
    {
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Notification>())).ReturnsAsync(new Notification());
        await _service.SendNotificationAsync("user1", "Test", "Message", NotificationType.Info);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Notification>()), Times.Once);
    }
    [Fact]
    public async Task GetUnreadCount_ShouldReturnCount()
    {
        _mockRepo.Setup(r => r.GetUnreadCountAsync("user1")).ReturnsAsync(5);
        var result = await _service.GetUnreadCountAsync("user1");
        Assert.Equal(5, result);
    }
}
