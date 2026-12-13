namespace Ragkivio.Persistence.Document;

using DocumentPersistence = Ragkivio.Persistence.Document.Document;
using DocumentStatusDomain = Ragkivio.Domain.Document.DocumentStatus;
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

    public IQueryable<ProjectIdDocuments> GetDocumentsByProjectIds(IReadOnlyList<Guid> ids, CancellationToken token)
    {
        return _context.Projects.Where(pre => ids.Contains(pre.Id))
            .SelectMany(pre => pre.Documents.Select(doc => new ProjectIdDocuments
            {
                ProjectId = pre.Id,
                Document = new DocumentDomain
                {
                    Id = doc.Id,
                    Title = doc.Title,
                    Metadata = new DocumentMetadata
                    {
                        CheckSum = doc.CheckSum,
                        FileExtension = doc.FileExtension,
                        FileName = doc.FileName,
                        MimeType = doc.MimeType,
                    },
                    Status = (DocumentStatusDomain)doc.Status,
                    CreatedAt = doc.CreatedAt,
                    UpdatedAt = doc.UpdatedAt,
                }
            }));
    }

    public async Task<DocumentDomain?> GetByCheckSumAsync(string checkSum, CancellationToken token)
    {
        return await this.GetAll()
            .FirstOrDefaultAsync(pre => pre.Metadata.CheckSum == checkSum, token);
    }
}