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

    public async override Task<ProjectDomain?> GetByIdAsync(Guid id, CancellationToken token = default(CancellationToken))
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

    public async Task<ProjectDomain?> GetByNameAsync(string name, CancellationToken token) =>
        await this.GetAll().Include(pre => pre.Documents)
            .FirstOrDefaultAsync(pre => pre.Name == name, token);

    public override async Task UpdateAsync(ProjectDomain entity, CancellationToken token = default(CancellationToken)) {
        TrackEntity(entity);

        var entityPersistence = await _dbSet.FindAsync(entity.Id, token);
        ArgumentNullException.ThrowIfNull(entityPersistence);

        foreach(var doc in entity.Documents)
        {
            if(doc.Id == Guid.Empty) continue;
            var docPersistence = await _context.Documents.FindAsync(doc.Id, token);

            if(docPersistence is null) continue;

            entityPersistence.Documents.Add(docPersistence);
        }

        HydratePersistenceEntity(entity, entityPersistence);
        _dbSet.Update(entityPersistence);
        await _context.SaveChangesAsync(token);
        HydrateDomainEntity(entityPersistence, entity);
    }

    public async Task<List<ProjectDomain>> GetByIdsAsync(Guid[] ids, CancellationToken token)
    {
        return await GetAll()
            .Where(pre => ids.Contains(pre.Id))
            .ToListAsync(token);
    }
}