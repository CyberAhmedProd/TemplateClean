using Ged.Domain.Entities;

namespace Ged.Domain.Interfaces;

public interface IDocumentRepository : IRepository<Document>
{
    Task<IEnumerable<Document>> GetByFolderIdAsync(int folderId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetByDocumentTypeIdAsync(int documentTypeId, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Document> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
