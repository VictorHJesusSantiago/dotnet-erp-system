using ERP.Domain.Common;

namespace ERP.Domain.Entities.DocumentManagement;

public class DocumentFolder : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public Guid? ParentFolderId { get; set; }
    public DocumentFolder? ParentFolder { get; set; }
    public string? OwnerId { get; set; }
    public bool IsShared { get; set; }
    public int SortOrder { get; set; }
    public ICollection<DocumentFolder> SubFolders { get; set; } = new List<DocumentFolder>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
