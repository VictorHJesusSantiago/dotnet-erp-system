using FluentValidation;

namespace ERP.Application.Validators.Features.Finance;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Account code is required")
            .MaximumLength(20).WithMessage("Account code must not exceed 20 characters")
            .Matches("^[A-Z0-9]+$").WithMessage("Account code must contain only uppercase letters and numbers");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Account name is required")
            .MaximumLength(200).WithMessage("Account name must not exceed 200 characters");

        RuleFor(x => x.AccountType)
            .NotEmpty().WithMessage("Account type is required")
            .Must(x => new[] { "Asset", "Liability", "Equity", "Revenue", "Expense" }.Contains(x))
            .WithMessage("Invalid account type");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required")
            .MaximumLength(3).WithMessage("Currency code must be 3 characters");
    }
}

public class CreateJournalEntryCommandValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryCommandValidator()
    {
        RuleFor(x => x.EntryDate)
            .NotEmpty().WithMessage("Entry date is required");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

        RuleFor(x => x.Lines)
            .NotEmpty().WithMessage("At least one journal entry line is required")
            .Must(x => x.Count >= 2).WithMessage("At least two journal entry lines are required");

        RuleFor(x => x.Lines)
            .Must(lines =>
            {
                var totalDebit = lines.Sum(l => l.DebitAmount);
                var totalCredit = lines.Sum(l => l.CreditAmount);
                return Math.Abs(totalDebit - totalCredit) < 0.01m;
            })
            .WithMessage("Total debits must equal total credits");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId)
                .NotEmpty().WithMessage("Account is required");

            line.RuleFor(l => l.DebitAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Debit amount must be non-negative");

            line.RuleFor(l => l.CreditAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Credit amount must be non-negative");

            line.RuleFor(l => l)
                .Must(l => l.DebitAmount > 0 || l.CreditAmount > 0)
                .WithMessage("Either debit or credit amount must be greater than zero");
        });
    }
}

public class CreateBudgetCommandValidator : AbstractValidator<CreateBudgetCommand>
{
    public CreateBudgetCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Budget name is required")
            .MaximumLength(200).WithMessage("Budget name must not exceed 200 characters");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100).WithMessage("Fiscal year must be between 2000 and 2100");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required")
            .GreaterThan(x => x.StartDate).WithMessage("End date must be after start date");

        RuleFor(x => x.Lines)
            .NotEmpty().WithMessage("At least one budget line is required");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId)
                .NotEmpty().WithMessage("Account is required");

            line.RuleFor(l => l.BudgetAmount)
                .GreaterThan(0).WithMessage("Budget amount must be greater than zero");
        });
    }
}
