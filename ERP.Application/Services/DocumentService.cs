using ERP.Application.Interfaces;
using ERP.Domain.Entities.DocumentManagement;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;
    public DocumentService(IDocumentRepository documentRepository) => _documentRepository = documentRepository;
    public async Task<Document?> GetByIdAsync(Guid id) => await _documentRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Document>> GetAllAsync() => await _documentRepository.GetAllAsync();
    public async Task<Document> CreateAsync(Document document) => await _documentRepository.AddAsync(document);
    public async Task UpdateAsync(Document document) => await _documentRepository.UpdateAsync(document);
    public async Task DeleteAsync(Guid id) => await _documentRepository.DeleteAsync(id);
    public async Task<IReadOnlyList<Document>> SearchAsync(string searchTerm) =>
        await _documentRepository.SearchAsync(searchTerm);
    public async Task ApproveAsync(Guid id, string approvedBy)
    {
        var doc = await _documentRepository.GetByIdAsync(id);
        if (doc == null) throw new Exception("Document not found.");
        if ((!string.IsNullOrWhiteSpace(doc.CreatedBy)
                && string.Equals(doc.CreatedBy, approvedBy, StringComparison.OrdinalIgnoreCase))
            || (!string.IsNullOrWhiteSpace(doc.OwnerId)
                && string.Equals(doc.OwnerId, approvedBy, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("The creator or owner cannot approve the same document.");

        doc.Status = DocumentStatus.Approved;
        await _documentRepository.UpdateAsync(doc);
        doc.AddDomainEvent(new DocumentApprovedEvent(doc, approvedBy));
    }
}
