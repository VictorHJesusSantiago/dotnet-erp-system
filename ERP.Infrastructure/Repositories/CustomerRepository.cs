using ERP.Domain.Entities.Sales;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Customer?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Code == code);
    public async Task<IReadOnlyList<Customer>> GetActiveCustomersAsync() =>
        await _dbSet.Where(c => c.Status == CustomerStatus.Active).ToListAsync();
    public async Task<IReadOnlyList<Customer>> SearchByNameAsync(string name) =>
        await _dbSet.Where(c => c.Name.Contains(name)).ToListAsync();
    public async Task<Customer?> GetWithOrdersAsync(Guid id) =>
        await _dbSet.Include(c => c.SalesOrders).FirstOrDefaultAsync(c => c.Id == id);
}
