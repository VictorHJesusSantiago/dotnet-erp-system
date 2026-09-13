using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ProjectComprehensiveTests
{
    [Fact]
    public void ProjectDetailDto_Should_Have_All_Fields()
    {
        var project = new ProjectDetailDto
        {
            Id = Guid.NewGuid(),
            ProjectCode = "PRJ001",
            Name = "Mobile App Development",
            Description = "Build a cross-platform mobile app",
            ManagerId = Guid.NewGuid(),
            ManagerName = "Jane Smith",
            CustomerId = Guid.NewGuid(),
            CustomerName = "Acme Corp",
            Budget = 200000m,
            SpentAmount = 75000m,
            StartDate = new DateTime(2024, 1, 1),
            EndDate = new DateTime(2024, 12, 31),
            Status = "Active",
            Priority = "High",
            TotalTasks = 100,
            CompletedTasks = 35,
            Tasks = new List<TaskDto>(),
            Milestones = new List<MilestoneDto>()
        };
        project.ProgressPercentage.Should().Be(35m);
        project.BudgetUtilization.Should().Be(37.5m);
    }

    [Fact]
    public void ProjectListDto_Should_Calculate_Progress()
    {
        var dto = new ProjectListDto { TotalTasks = 50, CompletedTasks = 25 };
        dto.ProgressPercentage.Should().Be(50m);
    }

    [Fact]
    public void ProjectListDto_Should_Calculate_Budget_Utilization()
    {
        var dto = new ProjectListDto { Budget = 100000m, SpentAmount = 45000m };
        dto.BudgetUtilization.Should().Be(45m);
    }
}

public class TaskComprehensiveTests
{
    [Fact]
    public void TaskDetailDto_Should_Have_All_Fields()
    {
        var task = new TaskDetailDto
        {
            Id = Guid.NewGuid(),
            TaskCode = "TSK001",
            ProjectId = Guid.NewGuid(),
            Name = "Design UI Mockups",
            Description = "Create wireframes and mockups",
            AssignedToId = Guid.NewGuid(),
            AssignedToName = "John Doe",
            Priority = "High",
            Status = "InProgress",
            EstimatedHours = 40m,
            ActualHours = 25m,
            StartDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14),
            CompletedDate = null,
            Progress = 62.5m,
            Dependencies = new List<TaskDependencyDto>(),
            Dependents = new List<TaskDependencyDto>()
        };
        task.Progress.Should().Be(62.5m);
        task.Priority.Should().Be("High");
    }

    [Fact]
    public void TaskDto_Should_Support_Various_Priorities()
    {
        var priorities = new[] { "Low", "Medium", "High", "Critical" };
        foreach (var priority in priorities)
        {
            var dto = new TaskDto { Priority = priority };
            dto.Priority.Should().Be(priority);
        }
    }

    [Fact]
    public void TaskDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "NotStarted", "InProgress", "Completed", "OnHold", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new TaskDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }
}

public class MilestoneComprehensiveTests
{
    [Fact]
    public void MilestoneDto_Should_Have_Correct_Fields()
    {
        var milestone = new MilestoneDto
        {
            Id = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            Name = "Alpha Release",
            Description = "First alpha release",
            DueDate = DateTime.UtcNow.AddMonths(2),
            CompletedDate = null,
            Status = "InProgress",
            TotalTasks = 15,
            CompletedTasks = 8,
            Tasks = new List<TaskDto>()
        };
        milestone.TotalTasks.Should().Be(15);
        milestone.Status.Should().Be("InProgress");
    }

    [Fact]
    public void MilestoneDto_Should_Handle_Completed_Milestone()
    {
        var milestone = new MilestoneDto
        {
            TotalTasks = 10,
            CompletedTasks = 10,
            Status = "Completed"
        };
        milestone.TotalTasks.Should().Be(10);
    }
}

public class TimeEntryTests
{
    [Fact]
    public void TimeEntryDto_Should_Have_Correct_Fields()
    {
        var entry = new TimeEntryDto
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            TaskName = "Design UI Mockups",
            EmployeeId = Guid.NewGuid(),
            EmployeeName = "John Doe",
            Date = DateTime.UtcNow,
            Hours = 8m,
            Description = "Working on wireframes",
            Billable = true,
            Approved = false
        };
        entry.Hours.Should().Be(8m);
        entry.Billable.Should().BeTrue();
    }

    [Fact]
    public void TimeEntryDto_Should_Handle_Non_Billable_Time()
    {
        var entry = new TimeEntryDto { Billable = false, Hours = 2m };
        entry.Billable.Should().BeFalse();
    }
}

public class ProjectExpenseTests
{
    [Fact]
    public void ProjectExpenseDto_Should_Have_Correct_Fields()
    {
        var expense = new ProjectExpenseDto
        {
            Id = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            Category = "Software",
            Description = "IDE License",
            Amount = 500m,
            ExpenseDate = DateTime.UtcNow,
            EmployeeId = Guid.NewGuid(),
            EmployeeName = "John Doe",
            Status = "Approved",
            ReceiptUrl = "https://storage.example.com/receipts/r001.pdf"
        };
        expense.Amount.Should().Be(500m);
        expense.Status.Should().Be("Approved");
    }

    [Fact]
    public void ProjectExpenseDto_Should_Support_Categories()
    {
        var categories = new[] { "Software", "Hardware", "Travel", "Training", "Consulting", "Other" };
        foreach (var category in categories)
        {
            var dto = new ProjectExpenseDto { Category = category };
            dto.Category.Should().Be(category);
        }
    }
}

public class GanttDataTests
{
    [Fact]
    public void GanttDataDto_Should_Have_Correct_Fields()
    {
        var gantt = new GanttDataDto
        {
            Tasks = new List<GanttTaskDto>
            {
                new GanttTaskDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Phase 1",
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddMonths(3),
                    Progress = 75m,
                    Dependencies = new List<Guid>()
                }
            },
            Milestones = new List<GanttMilestoneDto>
            {
                new GanttMilestoneDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Alpha Release",
                    Date = DateTime.UtcNow.AddMonths(2)
                }
            }
        };
        gantt.Tasks.Should().HaveCount(1);
        gantt.Milestones.Should().HaveCount(1);
    }
}

public class ProjectReportTests
{
    [Fact]
    public void ProjectSummaryReportDto_Should_Have_Correct_Fields()
    {
        var report = new ProjectSummaryReportDto
        {
            TotalProjects = 25,
            ActiveProjects = 15,
            CompletedProjects = 8,
            OnHoldProjects = 2,
            TotalBudget = 5000000m,
            TotalSpent = 2750000m,
            AverageCompletionRate = 65m,
            Projects = new List<ProjectListDto>()
        };
        report.TotalProjects.Should().Be(25);
        report.AverageCompletionRate.Should().Be(65m);
    }
}
