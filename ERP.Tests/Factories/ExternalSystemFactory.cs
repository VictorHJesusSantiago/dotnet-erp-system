using ERP.Domain.Entities.Integration;

namespace ERP.Tests.Factories;

public static class ExternalSystemFactory
{
    public static ExternalSystem CreateExternalSystem(string name = "Test System")
    {
        return new ExternalSystem
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"Test {name} integration",
            Type = ExternalSystemType.ERP,
            BaseUrl = "https://api.testsystem.com",
            Status = ExternalSystemStatus.Active,
            IsActive = true
        };
    }
}
