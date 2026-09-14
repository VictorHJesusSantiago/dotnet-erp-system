using ERP.Application.Services;
using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Interfaces;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepo;
    private readonly UserService _service;
    public UserServiceTests()
    {
        _mockRepo = new Mock<IUserRepository>();
        _service = new UserService(_mockRepo.Object);
    }
    [Fact]
    public async Task EmailExists_ShouldReturnTrue()
    {
        _mockRepo.Setup(r => r.EmailExistsAsync("test@email.com")).ReturnsAsync(true);
        var result = await _service.EmailExistsAsync("test@email.com");
        Assert.True(result);
    }
    [Fact]
    public async Task EmailExists_ShouldReturnFalse()
    {
        _mockRepo.Setup(r => r.EmailExistsAsync("test@email.com")).ReturnsAsync(false);
        var result = await _service.EmailExistsAsync("test@email.com");
        Assert.False(result);
    }
}
