namespace Ragkivio.Graphql.Dataloaders.Project;

using Ragkivio.Domain.Project;

internal static class ProjectDataLoaders
{
    [DataLoader(ServiceScope = DataLoaderServiceScope.OriginalScope)]
    public static async Task<Dictionary<Guid, List<Project>>> GetProjectsByDocumentsIds(IReadOnlyList<Guid> ids, [Service] IProjectRepository projectRepository, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}