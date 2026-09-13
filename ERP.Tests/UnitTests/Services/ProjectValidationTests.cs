using FluentAssertions;
using ERP.Application.Validators.Features.ProjectManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ProjectValidationTests
{
    [Fact]
    public async Task Should_Pass_Valid_Project()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "Website Redesign", "Redesign company website",
            null, DateTime.UtcNow, DateTime.UtcNow.AddMonths(6),
            50000m, "USD", null, "High priority");

        var validator = new CreateProjectCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_Project_Without_Name()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "", null, null, DateTime.UtcNow, null,
            50000m, "USD", null, null);

        var validator = new CreateProjectCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }

    [Fact]
    public async Task Should_Fail_Project_With_EndDate_Before_StartDate()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "Website Redesign", null, null,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(-1),
            50000m, "USD", null, null);

        var validator = new CreateProjectCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "EndDate");
    }

    [Fact]
    public async Task Should_Fail_Project_With_Negative_Budget()
    {
        var command = new CreateProjectCommand(
            "PRJ001", "Website Redesign", null, null,
            DateTime.UtcNow, null, -1000m, "USD", null, null);

        var validator = new CreateProjectCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Budget");
    }

    [Fact]
    public async Task Should_Pass_Valid_Task()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(), "TSK001", "Design homepage", "Create mockups",
            null, ERP.Domain.Enums.TaskPriority.High,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(5), 10m);

        var validator = new CreateTaskCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_Task_Without_Name()
    {
        var command = new CreateTaskCommand(
            Guid.NewGuid(), "TSK001", "", null, null,
            ERP.Domain.Enums.TaskPriority.Medium, null, null, null);

        var validator = new CreateTaskCommandValidator();
        var result = await validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Name");
    }
}
