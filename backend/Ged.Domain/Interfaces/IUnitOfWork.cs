namespace Ged.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IDocumentRepository Documents { get; }
    IUserRepository Users { get; }
    IRepository<Entities.DocumentType> DocumentTypes { get; }
    IRepository<Entities.Folder> Folders { get; }
    IRepository<Entities.Role> Roles { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
