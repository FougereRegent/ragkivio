using System.Diagnostics.CodeAnalysis;

namespace Ragkivio.Domain.Common;

public class Entity<T> : AggregateRoot 
where T : struct
{
    public T Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class Entity : Entity<Guid>;

public class EntityComparer : EqualityComparer<Entity>
{
    public override bool Equals(Entity? x, Entity? y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        return x?.Id == y?.Id;
    }

    public override int GetHashCode([DisallowNull] Entity obj) =>
        obj.Id.GetHashCode();
}