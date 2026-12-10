using Ragkivio.Domain.Common;

namespace Ragkivio.Domain.Document;

public interface IDocumentRepository : IGenericRepository<Document>
{
    Task<Document?> GetByTitleAsync(string title, CancellationToken token);

    Task<Dictionary<Guid, Document[]>> GetDocumentsByProjectIds(IReadOnlyList<Guid> ids, CancellationToken token); 

    Task<Document?> GetByCheckSumAsync(string checkSum, CancellationToken token);
}