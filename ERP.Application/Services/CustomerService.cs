using ERP.Application.Interfaces;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Exceptions;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    public CustomerService(ICustomerRepository customerRepository) => _customerRepository = customerRepository;
    public async Task<Customer?> GetByIdAsync(Guid id) => await _customerRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Customer>> GetAllAsync() => await _customerRepository.GetAllAsync();
    public async Task<Customer> CreateAsync(Customer customer)
    {
        var existing = await _customerRepository.GetByCodeAsync(customer.Code);
        if (existing != null) throw new Exception("Customer code already exists.");
        return await _customerRepository.AddAsync(customer);
    }
    public async Task UpdateAsync(Customer customer) => await _customerRepository.UpdateAsync(customer);
    public async Task DeleteAsync(Guid id) => await _customerRepository.DeleteAsync(id);
    public async Task<Customer?> GetByCodeAsync(string code) => await _customerRepository.GetByCodeAsync(code);
    public async Task<IReadOnlyList<Customer>> SearchByNameAsync(string name) =>
        await _customerRepository.SearchByNameAsync(name);
}
