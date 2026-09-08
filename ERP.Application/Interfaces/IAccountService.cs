using ERP.Domain.Entities.Finance;

namespace ERP.Application.Interfaces;

public interface IAccountService
{
    Task<Account?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Account>> GetAllAsync();
    Task<Account> CreateAsync(Account account);
    Task UpdateAsync(Account account);
    Task DeleteAsync(Guid id);
    Task<Account?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Account>> GetChartOfAccountsAsync();
}
