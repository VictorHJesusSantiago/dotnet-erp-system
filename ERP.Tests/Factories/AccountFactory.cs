using ERP.Domain.Entities.Finance;

namespace ERP.Tests.Factories;

public static class AccountFactory
{
    public static Account CreateAccount(string code = "1000", string name = "Cash", AccountType type = AccountType.Asset)
    {
        return new Account
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Type = type,
            SubType = AccountSubType.CurrentAsset,
            Balance = 0,
            IsActive = true
        };
    }
    public static List<Account> CreateAccounts(int count)
    {
        var accounts = new List<Account>();
        for (int i = 1; i <= count; i++)
            accounts.Add(CreateAccount($"{1000 + i}", $"Account{i}"));
        return accounts;
    }
}
