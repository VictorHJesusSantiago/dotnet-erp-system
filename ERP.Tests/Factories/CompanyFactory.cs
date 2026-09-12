using ERP.Domain.Entities.Settings;

namespace ERP.Tests.Factories;

public static class CompanyFactory
{
    public static Company CreateCompany(string name = "Test Company")
    {
        return new Company
        {
            Id = Guid.NewGuid(),
            Name = name,
            LegalName = name,
            TaxId = "123456789",
            Address = "123 Business St",
            City = "New York",
            State = "NY",
            Country = "USA",
            Phone = "1234567890",
            Email = "info@testcompany.com"
        };
    }
}
