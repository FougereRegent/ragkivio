using Microsoft.EntityFrameworkCore;
using Ragkivio.Application.Configuration;
using Ragkivio.Persistence.Common.Entities;

namespace Ragkivio.Persistence.Common;

internal abstract class GenericRepository<T_IN, T_OUT> : Domain.Common.IGenericRepository<T_OUT> where T_IN : Entity where T_OUT : Domain.Common.Entity
{

    protected readonly DbSet<T_IN> _dbSet;
    protected readonly RagkivioContext _context;
    protected readonly IDomainEventCollector _domainEventCollector;

    private protected abstract IQueryable<T_OUT> ProjectionToDomain(IQueryable<T_IN> collection);

    private protected abstract T_IN ToPersistence(T_OUT entity);
    private protected abstract T_OUT ToDomain(T_IN entity);
    private protected abstract void HydratePersistenceEntity(T_OUT domainEntity, T_IN persistenceEntity);
    private protected abstract void HydrateDomainEntity(T_IN persistenceEntity, T_OUT domainEntity);

    private protected IEnumerable<T_IN> ToPersistence(IEnumerable<T_OUT> entities) =>
        entities.Select(pre => ToPersistence(pre));

    private protected IEnumerable<T_OUT> ToDomain(IEnumerable<T_IN> entities) =>
        entities.Select(pre => ToDomain(pre));

    protected void TrackEntity(params T_OUT[] entities) => _domainEventCollector.Track(entities);

    public GenericRepository(RagkivioContext context, IDomainEventCollector domainEventCollector)
    {
        this._context = context;
        this._dbSet = context.Set<T_IN>();
        this._domainEventCollector = domainEventCollector;
    }

    public async Task DeleteAsync(T_OUT entity, bool softDelete = true, CancellationToken token = default)
    {
        TrackEntity(entity);
        var persistenceEntity = ToPersistence(entity);

        if (softDelete)
        {
            persistenceEntity = await _dbSet.FindAsync(persistenceEntity.Id, token);
            if (persistenceEntity != null) _dbSet.Remove(persistenceEntity);
        }
        else
        {
            await _dbSet.Where(pre => pre.Id == persistenceEntity.Id)
                .ExecuteDeleteAsync(token);
        }
        await _context.SaveChangesAsync(token);
    }

    public async Task DeleteAsync(IEnumerable<T_OUT> entities, bool softDelete = true, CancellationToken token = default)
    {
        var domainEntities = entities.ToArray();
        TrackEntity(domainEntities);

        if (softDelete)
        {
            var length = entities.Count();
            var deleteEntites = new T_IN?[entities.Count()];
            var i = 0;
            foreach (var entity in entities) 
                deleteEntites[i++] = await _dbSet.FindAsync(entity.Id, token);

            _dbSet.RemoveRange(deleteEntites.Where(pre => pre != null)
                .ToArray()!);
        }
        else
        {
            var persistenceEntities = ToPersistence(domainEntities)
                .Select(pre => pre.Id)
                .ToHashSet();

            await _dbSet.Where(pre => persistenceEntities.Contains(pre.Id))
                .ExecuteDeleteAsync(token);
        }
        await _context.SaveChangesAsync(token);
    }

    public IQueryable<T_OUT> GetAll() =>
        ProjectionToDomain(_dbSet.AsQueryable());

    public async virtual Task<T_OUT?> GetByIdAsync(Guid id, CancellationToken token = default)
    {
        var result = await _dbSet.FirstOrDefaultAsync(pre => pre.Id == id, token);
        return result is not null ? ToDomain(result) : null;
    }

    public async Task<T_OUT> SaveAsync(T_OUT entity, CancellationToken token = default)
    {
        TrackEntity(entity);

        var persistenceEntity = ToPersistence(entity);
        await _dbSet.AddAsync(persistenceEntity, token);
        await _context.SaveChangesAsync(token);
        return ToDomain(persistenceEntity);
    }

    public virtual async Task<IEnumerable<T_OUT>> SaveAsync(IEnumerable<T_OUT> entities, CancellationToken token = default)
    {
        var domainEntities = entities.ToArray();
        TrackEntity(domainEntities);

        var persistenceEntities = ToPersistence(domainEntities)
            .ToHashSet();
        await _dbSet.AddRangeAsync(persistenceEntities, token);
        await _context.SaveChangesAsync(token);
        return ToDomain(persistenceEntities);
    }

    public virtual async Task UpdateAsync(T_OUT entity, CancellationToken token = default)
    {
        TrackEntity(entity);

        var entityPersistence = await _dbSet.FindAsync(entity.Id);
        ArgumentNullException.ThrowIfNull(entityPersistence);

        HydratePersistenceEntity(entity, entityPersistence);
        _dbSet.Update(entityPersistence);
        await _context.SaveChangesAsync(token);
        HydrateDomainEntity(entityPersistence, entity);
    }

    public async Task UpdateAsync(IEnumerable<T_OUT> entities, CancellationToken token = default)
    {
        foreach (var entity in entities)
        {
            TrackEntity(entity);
            var entityPersistence = await _dbSet.FindAsync(entity.Id, token);
            ArgumentNullException.ThrowIfNull(entityPersistence);
            HydratePersistenceEntity(entity, entityPersistence);
            _dbSet.Update(entityPersistence);
        }
        await _context.SaveChangesAsync(token);
    }
}