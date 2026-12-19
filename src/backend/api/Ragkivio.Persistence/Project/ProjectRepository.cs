namespace Ragkivio.Persistence.Project;

using ProjectPersistence = Ragkivio.Persistence.Project.Project;
using ProjectDomain = Ragkivio.Domain.Project.Project;
using Ragkivio.Application.Configuration;
using Ragkivio.Domain.Project;
using Ragkivio.Persistence.Common;
using Microsoft.EntityFrameworkCore;

internal sealed class ProjectRepository : GenericRepository<ProjectPersistence, ProjectDomain>, IProjectRepository
{
    public ProjectRepository(RagkivioContext context, IDomainEventCollector domainEventCollector)
        : base(context, domainEventCollector)
    {

    }

    public override async Task<ProjectDomain?> GetByIdAsync(Guid id, CancellationToken token = default(CancellationToken))
    {
        var result = await _dbSet.Include(pre => pre.Documents)
            .FirstOrDefaultAsync(pre => pre.Id == id, token);

        return result is not null ? ToDomain(result) : null;
    }

    private protected override void HydratePersistenceEntity(ProjectDomain domainEntity, ProjectPersistence persistenceEntity)
    {
        ProjectMapper.Hydrate(domainEntity, persistenceEntity);
    }

    private protected override void HydrateDomainEntity(ProjectPersistence persistenceEntity, ProjectDomain domainEntity)
    {
        ProjectMapper.Hydrate(persistenceEntity, domainEntity);
    }

    private protected override IQueryable<ProjectDomain> ProjectionToDomain(IQueryable<ProjectPersistence> collection)
    {
        return collection.ProjectToDomain();
    }

    private protected override ProjectDomain ToDomain(ProjectPersistence entity)
    {
        return ProjectMapper.ToDomain(entity);
    }

    private protected override ProjectPersistence ToPersistence(ProjectDomain entity)
    {
        return ProjectMapper.ToPersistence(entity);
    }

    public async Task<ProjectDomain?> GetByNameAsync(string name, CancellationToken token)
    {
        var result = await this._dbSet.Include(pre => pre.Documents)
            .FirstOrDefaultAsync(pre => pre.Name == name, token);

        return result is null ? null : ToDomain(result);
    }

    protected override async Task<ProjectPersistence> UpdateLogicAsync(ProjectDomain entity, CancellationToken token = default(CancellationToken))
    {
        TrackEntity(entity);

        var entityPersistence = await _dbSet.FindAsync([entity.Id], token);
        ArgumentNullException.ThrowIfNull(entityPersistence);

        foreach (var doc in entity.Documents)
        {
            var document = await _context.Documents.FindAsync([doc.Id], token);
            if (document is not null) entityPersistence.Documents.Add(document);
        }

        HydratePersistenceEntity(entity, entityPersistence);
        return entityPersistence;
    }

    public async Task<List<ProjectDomain>> GetByIdsAsync(Guid[] ids, CancellationToken token)
    {
        var projects = await _dbSet.AsQueryable()
            .Include(pre => pre.Documents)
            .Where(pre => ids.Contains(pre.Id))
            .ToListAsync(token);

        return [.. projects.Select(ToDomain)];
    }

    public async Task UpdateAsync(IReadOnlyList<ProjectDomain> projects, CancellationToken token)
    {
        var persistenceEntities = new Dictionary<Guid, ProjectPersistence>();
        foreach (var project in projects)
        {
            var persistenceProject = await UpdateLogicAsync(project, token);
            persistenceEntities.Add(project.Id, persistenceProject);
        }
        await _context.SaveChangesAsync(token);

        foreach (var project in projects)
        {
            var persistenceEntity = persistenceEntities[project.Id];
            HydrateDomainEntity(persistenceEntity, project);
        }
    }

    public async Task<Dictionary<Guid, List<ProjectDomain>>> GetProjectsByDocumentIds(IReadOnlyList<Guid> ids, CancellationToken token)
    {
        var result = await _context.Documents
            .Where(pre => ids.Contains(pre.Id))
            .ToDictionaryAsync(pre => pre.Id, pre => ToDomain(pre.Projects).ToList(), token);
        return result;
    }
}