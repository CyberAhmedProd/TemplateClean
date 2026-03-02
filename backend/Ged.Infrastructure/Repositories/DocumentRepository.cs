using Ged.Domain.Entities;
using Ged.Domain.Interfaces;
using Ged.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ged.Infrastructure.Repositories;

public class DocumentRepository : Repository<Document>, IDocumentRepository
{
    public DocumentRepository(GedDbContext context) : base(context) { }

    public override async Task<Document?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.DocumentType)
            .Include(d => d.Folder)
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetByFolderIdAsync(int folderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.DocumentType)
            .Include(d => d.UploadedBy)
            .Where(d => d.FolderId == folderId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetByDocumentTypeIdAsync(int documentTypeId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Folder)
            .Include(d => d.UploadedBy)
            .Where(d => d.DocumentTypeId == documentTypeId)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Document> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(d => d.DocumentType)
            .Include(d => d.Folder)
            .Include(d => d.UploadedBy)
            .OrderByDescending(d => d.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
