using ERP.Application.Interfaces;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    public AccountService(IAccountRepository accountRepository) => _accountRepository = accountRepository;
    public async Task<Account?> GetByIdAsync(Guid id) => await _accountRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Account>> GetAllAsync() => await _accountRepository.GetAllAsync();
    public async Task<Account> CreateAsync(Account account)
    {
        var existing = await _accountRepository.GetByCodeAsync(account.Code);
        if (existing != null) throw new AccountAlreadyExistsException(account.Code);
        return await _accountRepository.AddAsync(account);
    }
    public async Task UpdateAsync(Account account) => await _accountRepository.UpdateAsync(account);
    public async Task DeleteAsync(Guid id) => await _accountRepository.DeleteAsync(id);
    public async Task<Account?> GetByCodeAsync(string code) => await _accountRepository.GetByCodeAsync(code);
    public async Task<IReadOnlyList<Account>> GetChartOfAccountsAsync() =>
        await _accountRepository.GetChartOfAccountsAsync();
}
