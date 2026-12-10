namespace Ragkivio.Persistence.Document;

using DocumentPersistence = Ragkivio.Persistence.Document.Document;
using DocumentDomain = Ragkivio.Domain.Document.Document;
using Ragkivio.Application.Configuration;
using Ragkivio.Domain.Document;
using Ragkivio.Persistence.Common;
using Microsoft.EntityFrameworkCore;

internal sealed class DocumentRepository : GenericRepository<DocumentPersistence, DocumentDomain>, IDocumentRepository
{
    private readonly IDbContextFactory<RagkivioContext> _contextFactory;

    public DocumentRepository(RagkivioContext context, IDbContextFactory<RagkivioContext> contextFactory, IDomainEventCollector domainEventCollector)
        : base(context, domainEventCollector)
    {
        _contextFactory = contextFactory;
    }

    private protected override void HydratePersistenceEntity(DocumentDomain domainEntity, DocumentPersistence persistenceEntity)
    {
        DocumentMapper.Hydrate(domainEntity, persistenceEntity);
    }

    private protected override void HydrateDomainEntity(DocumentPersistence persistenceEntity, DocumentDomain domainEntity)
    {
        DocumentMapper.Hydrate(persistenceEntity, domainEntity);
    }

    private protected override IQueryable<DocumentDomain> ProjectionToDomain(IQueryable<DocumentPersistence> collection)
    {
        return collection.DocumentToDomain();
    }

    private protected override DocumentDomain ToDomain(DocumentPersistence entity)
    {
        return DocumentMapper.ToDomain(entity);
    }

    private protected override DocumentPersistence ToPersistence(DocumentDomain entity)
    {
        return DocumentMapper.ToPersistence(entity);
    }

    public async Task<DocumentDomain?> GetByTitleAsync(string title, CancellationToken token) =>
        await this.GetAll().FirstOrDefaultAsync(pre => pre.Title == title, token);

    public async Task<Dictionary<Guid, DocumentDomain[]>> GetDocumentsByProjectIds(IReadOnlyList<Guid> ids, CancellationToken token)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(token);
        return await context.Projects.Include(pre => pre.Documents)
            .Where(pre => ids.Contains(pre.Id))
            .ToDictionaryAsync(
                    keys => keys.Id,
                    items => items.Documents.AsQueryable().DocumentToDomain().ToArray() ?? Array.Empty<DocumentDomain>(),
                    token);
    }

    public async Task<DocumentDomain?> GetByCheckSumAsync(string checkSum, CancellationToken token)
    {
        return await this.GetAll()
            .FirstOrDefaultAsync(pre => pre.Metadata.CheckSum == checkSum, token);
    }
}