using ERP.Domain.Entities.Sales;

namespace ERP.Application.Interfaces;

public interface ICustomerService
{
    Task<Customer?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer> CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(Guid id);
    Task<Customer?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Customer>> SearchByNameAsync(string name);
}
