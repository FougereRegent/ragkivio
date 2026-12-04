
namespace Ragkivio.Graphql.Dataloaders.Document;

using Ragkivio.Domain.Document;

internal static class DocumentDataLoaders
{
    [DataLoader(ServiceScope = DataLoaderServiceScope.OriginalScope)]
    public static async Task<Dictionary<Guid, Document[]>> GetDocumentByProjectIds(IReadOnlyList<Guid> ids,
            [Service] IDocumentRepository documentRepository,
            CancellationToken token) => await documentRepository.GetDocumentsByProjectIds(ids, token);
}