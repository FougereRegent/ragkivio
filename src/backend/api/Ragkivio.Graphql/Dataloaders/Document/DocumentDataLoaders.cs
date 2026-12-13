
namespace Ragkivio.Graphql.Dataloaders.Document;

using GreenDonut.Data;
using Ragkivio.Domain.Document;

internal static class DocumentDataLoaders
{
    [DataLoader(ServiceScope = DataLoaderServiceScope.OriginalScope)]
    public static async Task<Dictionary<Guid, Page<Document>>> GetDocumentByProjectIds(IReadOnlyList<Guid> ids,
            [Service] IDocumentRepository documentRepository,
            PagingArguments pagingArguments,
            CancellationToken token)
    {
        
        return await documentRepository.GetDocumentsByProjectIds(ids, token)
            .OrderBy(pre => pre.Document.Id)
            .ToBatchPageAsync(k => k.ProjectId, v => v.Document, pagingArguments, token);
    }
}