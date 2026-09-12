using ERP.Domain.Entities.DocumentManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class DocumentRepository : Repository<Document>, IDocumentRepository
{
    public DocumentRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Document?> GetByTitleAsync(string title) =>
        await _dbSet.FirstOrDefaultAsync(d => d.Title == title);
    public async Task<IReadOnlyList<Document>> GetByTypeAsync(Guid typeId) =>
        await _dbSet.Where(d => d.DocumentTypeId == typeId).ToListAsync();
    public async Task<IReadOnlyList<Document>> GetByFolderAsync(Guid? folderId) =>
        await _dbSet.Where(d => d.FolderId == folderId).ToListAsync();
    public async Task<IReadOnlyList<Document>> GetByStatusAsync(DocumentStatus status) =>
        await _dbSet.Where(d => d.Status == status).ToListAsync();
    public async Task<IReadOnlyList<Document>> SearchAsync(string searchTerm) =>
        await _dbSet.Where(d => d.Title.Contains(searchTerm) || d.Description.Contains(searchTerm)).ToListAsync();
}
