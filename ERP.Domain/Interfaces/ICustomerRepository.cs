using ERP.Domain.Entities.Sales;

namespace ERP.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Customer>> GetActiveCustomersAsync();
    Task<IReadOnlyList<Customer>> SearchByNameAsync(string name);
    Task<Customer?> GetWithOrdersAsync(Guid id);
}
