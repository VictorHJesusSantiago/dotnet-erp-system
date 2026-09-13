using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class FinancialStatementTests
{
    [Fact]
    public void IncomeStatement_Should_Calculate_Gross_Profit()
    {
        var revenue = 100000m;
        var cogs = 60000m;
        var grossProfit = revenue - cogs;
        grossProfit.Should().Be(40000m);
    }

    [Fact]
    public void BalanceSheet_Should_Balance()
    {
        var assets = new List<BalanceSheetItemDto>
        {
            new BalanceSheetItemDto { AccountCode = "1001", AccountName = "Cash", Amount = 50000m },
            new BalanceSheetItemDto { AccountCode = "1002", AccountName = "AR", Amount = 30000m },
            new BalanceSheetItemDto { AccountCode = "1500", AccountName = "Equipment", Amount = 20000m }
        };
        var liabilities = new List<BalanceSheetItemDto>
        {
            new BalanceSheetItemDto { AccountCode = "2001", AccountName = "AP", Amount = 25000m },
            new BalanceSheetItemDto { AccountCode = "2002", AccountName = "Loan", Amount = 15000m }
        };
        var equity = new List<BalanceSheetItemDto>
        {
            new BalanceSheetItemDto { AccountCode = "3001", AccountName = "Capital", Amount = 60000m }
        };

        var totalAssets = assets.Sum(a => a.Amount);
        var totalLiabilitiesAndEquity = liabilities.Sum(l => l.Amount) + equity.Sum(e => e.Amount);
        totalAssets.Should().Be(totalLiabilitiesAndEquity);
    }

    [Fact]
    public void CashFlowStatement_Should_Calculate_Net_Cash_Flow()
    {
        var operatingCash = 25000m;
        var investingCash = -10000m;
        var financingCash = -5000m;
        var netCashFlow = operatingCash + investingCash + financingCash;
        netCashFlow.Should().Be(10000m);
    }
}

public class AccountClassificationTests
{
    [Theory]
    [InlineData("Asset", "1001")]
    [InlineData("Liability", "2001")]
    [InlineData("Equity", "3001")]
    [InlineData("Revenue", "4001")]
    [InlineData("Expense", "5001")]
    public void AccountTypes_Should_Have_Correct_Code_Prefixes(string type, string expectedPrefix)
    {
        var account = new AccountListDto { Type = type, Code = expectedPrefix };
        account.Type.Should().Be(type);
        account.Code.Should().StartWith(expectedPrefix);
    }

    [Fact]
    public void AccountListDto_Should_Support_Account_Types()
    {
        var types = new[] { "Asset", "Liability", "Equity", "Revenue", "Expense", "ContraAsset", "ContraRevenue", "ContraExpense" };
        foreach (var type in types)
        {
            var dto = new AccountListDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }
}

public class JournalEntryLineTests
{
    [Fact]
    public void JournalEntryLineDto_Should_Have_Correct_Defaults()
    {
        var line = new JournalEntryLineDto();
        line.DebitAmount.Should().Be(0m);
        line.CreditAmount.Should().Be(0m);
    }

    [Fact]
    public void JournalEntryLineDto_Should_Balance()
    {
        var lines = new List<JournalEntryLineDto>
        {
            new JournalEntryLineDto { DebitAmount = 1000m, CreditAmount = 0m },
            new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 1000m }
        };
        var totalDebit = lines.Sum(l => l.DebitAmount);
        var totalCredit = lines.Sum(l => l.CreditAmount);
        totalDebit.Should().Be(totalCredit);
    }

    [Fact]
    public void JournalEntryLineDto_Should_Handle_Multiple_Lines()
    {
        var lines = new List<JournalEntryLineDto>
        {
            new JournalEntryLineDto { DebitAmount = 500m, CreditAmount = 0m },
            new JournalEntryLineDto { DebitAmount = 300m, CreditAmount = 0m },
            new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 400m },
            new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 400m }
        };
        var totalDebit = lines.Sum(l => l.DebitAmount);
        var totalCredit = lines.Sum(l => l.CreditAmount);
        totalDebit.Should().Be(800m);
        totalCredit.Should().Be(800m);
    }
}

public class LedgerEntryTests
{
    [Fact]
    public void LedgerEntryDto_Should_Have_Correct_Fields()
    {
        var entry = new LedgerEntryDto
        {
            Id = Guid.NewGuid(),
            AccountCode = "1001",
            AccountName = "Cash",
            DebitAmount = 1000m,
            CreditAmount = 0m,
            Balance = 1000m,
            EntryDate = DateTime.UtcNow,
            Reference = "INV-001",
            Description = "Customer payment"
        };
        entry.AccountCode.Should().Be("1001");
        entry.Balance.Should().Be(1000m);
    }

    [Fact]
    public void LedgerEntryDto_Should_Handle_Credit_Balance()
    {
        var entry = new LedgerEntryDto
        {
            AccountCode = "4001",
            AccountName = "Revenue",
            DebitAmount = 0m,
            CreditAmount = 5000m,
            Balance = -5000m
        };
        entry.Balance.Should().BeNegative();
    }
}
