using ERP.Domain.Entities.Sales;

namespace ERP.Tests.Factories;

public static class CustomerFactory
{
    public static Customer CreateCustomer(string code = "CUST001", string name = "Test Customer")
    {
        return new Customer
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Email = "customer@test.com",
            Phone = "1234567890",
            CreditLimit = 10000,
            Status = CustomerStatus.Active
        };
    }
    public static List<Customer> CreateCustomers(int count)
    {
        var customers = new List<Customer>();
        for (int i = 1; i <= count; i++)
            customers.Add(CreateCustomer($"CUST{i:D3}", $"Customer{i}"));
        return customers;
    }
}
