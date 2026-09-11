using ERP.Domain.Entities.Finance;

namespace ERP.Domain.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<Account?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Account>> GetByTypeAsync(AccountType type);
    Task<IReadOnlyList<Account>> GetActiveAccountsAsync();
    Task<IReadOnlyList<Account>> GetChartOfAccountsAsync();
}
