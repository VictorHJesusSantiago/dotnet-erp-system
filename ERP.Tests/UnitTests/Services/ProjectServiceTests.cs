using FluentAssertions;
using ERP.Application.Features.ProjectManagement.Projects.Commands;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _repositoryMock;

    public ProjectServiceTests()
    {
        _repositoryMock = new Mock<IProjectRepository>();
    }

    [Fact]
    public async Task CreateProject_ShouldReturnNewProject()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "Website Redesign", "Redesign company website",
            null, DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            50000m, "USD", null, "High priority project");

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Project { Id = Guid.NewGuid() });

        var handler = new CreateProjectHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProject_WithNegativeBudget_ShouldFailValidation()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "Website Redesign", null, null, DateTime.UtcNow, null,
            -1000m, "USD", null, null);

        var validator = new CreateProjectCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Budget");
    }

    [Fact]
    public async Task CreateTask_ShouldReturnNewTask()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(), "TSK001", "Design homepage", "Create mockups",
            null, TaskPriority.High, DateTime.UtcNow, DateTime.UtcNow.AddDays(5), 10m);

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Project { Id = Guid.NewGuid() });

        var validator = new CreateTaskCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task CreateTask_WithEmptyName_ShouldFailValidation()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(), "TSK001", "", null, null,
            TaskPriority.Medium, null, null, null);

        var validator = new CreateTaskCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task LogTimeEntry_WithFutureDate_ShouldFailValidation()
    {
        var command = new LogTimeEntryCommand(
            Guid.NewGuid(), null, Guid.NewGuid(), DateTime.UtcNow.AddDays(1),
            8m, "Work on design", false);

        var validator = new LogTimeEntryCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Date");
    }

    [Fact]
    public async Task LogTimeEntry_WithZeroHours_ShouldFailValidation()
    {
        var command = new LogTimeEntryCommand(
            Guid.NewGuid(), null, Guid.NewGuid(), DateTime.UtcNow,
            0m, "Work on design", false);

        var validator = new LogTimeEntryCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Hours");
    }
}
