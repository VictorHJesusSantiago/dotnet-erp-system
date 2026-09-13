using ERP.Domain.Entities.DocumentManagement;

namespace ERP.Tests.Factories;

public static class DocumentFactory
{
    public static Document CreateDocument(string title = "Test Document")
    {
        return new Document
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = $"Test {title}",
            FileName = $"{title.ToLower().Replace(" ", "_")}.pdf",
            DocumentTypeId = Guid.NewGuid(),
            Status = DocumentStatus.Draft,
            Version = "1.0"
        };
    }
}
