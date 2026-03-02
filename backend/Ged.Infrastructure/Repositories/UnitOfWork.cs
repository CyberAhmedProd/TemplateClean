using Ged.Domain.Entities;
using Ged.Domain.Interfaces;
using Ged.Infrastructure.Data;

namespace Ged.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly GedDbContext _context;
    private IDocumentRepository? _documents;
    private IUserRepository? _users;
    private IRepository<DocumentType>? _documentTypes;
    private IRepository<Folder>? _folders;
    private IRepository<Role>? _roles;

    public UnitOfWork(GedDbContext context)
    {
        _context = context;
    }

    public IDocumentRepository Documents => _documents ??= new DocumentRepository(_context);
    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IRepository<DocumentType> DocumentTypes => _documentTypes ??= new Repository<DocumentType>(_context);
    public IRepository<Folder> Folders => _folders ??= new Repository<Folder>(_context);
    public IRepository<Role> Roles => _roles ??= new Repository<Role>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
