namespace ERP.Domain.Constants;

public static class ProjectConstants
{
    public const int MaxProjectNameLength = 200;
    public const int MaxProjectCodeLength = 20;
    public const int MaxTaskNameLength = 200;
    public const int MaxTaskCodeLength = 20;
    public const int MaxMilestoneNameLength = 200;
    public const int MaxResourceNameLength = 100;
    public const int MaxResourceCodeLength = 20;
    public const int MaxNotesLength = 2000;
    public const int MaxDescriptionLength = 2000;
    public const int MaxExpenseCategoryLength = 100;
    public const int MaxReportNameLength = 200;
    public const int MaxReportTypeLength = 50;
    public const int MaxPriorityLength = 20;
    public const int MaxStatusLength = 50;
    public const int MaxDependencyTypeLength = 20;
    public const int MaxTimeEntryNotesLength = 500;
    public const decimal MinBudget = 0m;
    public const decimal MaxBudget = 99999999.99m;
    public const decimal MinHours = 0.25m;
    public const decimal MaxHoursPerDay = 24m;
    public const int MaxTasksPerProject = 500;
    public const int MaxResourcesPerProject = 100;
}
