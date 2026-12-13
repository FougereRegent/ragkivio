using Ragkivio.Domain.Common;

namespace Ragkivio.Domain.Document;

public sealed class ProjectIdDocuments
{
    public Guid ProjectId { get; set; }
    public Document Document { get; set; } = new();
}

public interface IDocumentRepository : IGenericRepository<Document>
{
    Task<Document?> GetByTitleAsync(string title, CancellationToken token);

    IQueryable<ProjectIdDocuments> GetDocumentsByProjectIds(IReadOnlyList<Guid> ids, CancellationToken token);

    Task<Document?> GetByCheckSumAsync(string checkSum, CancellationToken token);
}