using ERP.Domain.Entities.DocumentManagement;

namespace ERP.Application.Interfaces;

public interface IDocumentService
{
    Task<Document?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Document>> GetAllAsync();
    Task<Document> CreateAsync(Document document);
    Task UpdateAsync(Document document);
    Task DeleteAsync(Guid id);
    Task<IReadOnlyList<Document>> SearchAsync(string searchTerm);
    Task ApproveAsync(Guid id, string approvedBy);
}
