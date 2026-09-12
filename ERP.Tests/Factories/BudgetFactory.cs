using ERP.Domain.Entities.Finance;

namespace ERP.Tests.Factories;

public static class BudgetFactory
{
    public static Budget CreateBudget(string name = "Test Budget", int year = 2024)
    {
        return new Budget
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name}",
            FiscalYear = year,
            TotalAmount = 1000000,
            Status = BudgetStatus.Active
        };
    }
}
