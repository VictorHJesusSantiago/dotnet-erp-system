using ERP.Domain.Entities.DocumentManagement;

namespace ERP.Domain.Interfaces;

public interface IDocumentRepository : IRepository<Document>
{
    Task<Document?> GetByTitleAsync(string title);
    Task<IReadOnlyList<Document>> GetByTypeAsync(Guid typeId);
    Task<IReadOnlyList<Document>> GetByFolderAsync(Guid? folderId);
    Task<IReadOnlyList<Document>> GetByStatusAsync(DocumentStatus status);
    Task<IReadOnlyList<Document>> SearchAsync(string searchTerm);
}
