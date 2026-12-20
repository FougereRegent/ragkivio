using Ragkivio.Domain.Common;

namespace Ragkivio.Domain.Project;

public interface IProjectRepository : IGenericRepository<Project> {
    Task<Project?> GetByNameAsync(string name, CancellationToken token);
    Task<List<Project>> GetByIdsAsync(Guid[] ids, CancellationToken token);
    Task UpdateAsync(IReadOnlyList<Project> projects, CancellationToken token);
    Task<Dictionary<Guid, List<Project>>> GetProjectsByDocumentIds(IReadOnlyList<Guid> ids, CancellationToken token);
}