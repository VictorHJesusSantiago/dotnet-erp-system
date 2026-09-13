using ERP.Domain.Entities.Email;

namespace ERP.Tests.Factories;

public static class EmailTemplateFactory
{
    public static EmailTemplate CreateEmailTemplate(string name = "Welcome Email")
    {
        return new EmailTemplate
        {
            Id = Guid.NewGuid(),
            Name = name,
            Subject = $"Welcome to ERP System",
            Body = "<h1>Welcome!</h1><p>Thank you for joining our system.</p>",
            Category = "Onboarding",
            Module = "UserManagement",
            IsActive = true
        };
    }
}
