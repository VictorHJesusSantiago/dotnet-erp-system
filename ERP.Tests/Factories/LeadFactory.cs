using ERP.Domain.Entities.CRM;

namespace ERP.Tests.Factories;

public static class LeadFactory
{
    public static Lead CreateLead(string firstName = "John", string lastName = "Doe")
    {
        return new Lead
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Email = $"{firstName.ToLower()}.{lastName.ToLower()}@lead.com",
            Phone = "1234567890",
            Company = "Test Company",
            Status = LeadStatus.New,
            Source = LeadSource.Website
        };
    }
}
