using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class AccountRepository : Repository<Account>, IAccountRepository
{
    public AccountRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Account?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(a => a.Code == code);
    public async Task<IReadOnlyList<Account>> GetByTypeAsync(AccountType type) =>
        await _dbSet.Where(a => a.Type == type).ToListAsync();
    public async Task<IReadOnlyList<Account>> GetActiveAccountsAsync() =>
        await _dbSet.Where(a => a.IsActive).ToListAsync();
    public async Task<IReadOnlyList<Account>> GetChartOfAccountsAsync() =>
        await _dbSet.OrderBy(a => a.Code).ToListAsync();
}
