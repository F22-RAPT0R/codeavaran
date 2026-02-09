using Domain;
using Domain.Repositories;

namespace Persistence.Repositories.Base;

public class BaseCommandRepository<T>(AppDbContext context) : IBaseCommandRepository<T> where T:BaseEntity
{
    public virtual async Task<bool> AddAsync(T entity, CancellationToken cancellationToken)
    {
        context.Set<T>().Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public virtual async Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken)
    {
        context.Set<T>().Update(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public virtual async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await context.Set<T>().FindAsync(id);
        if (entity == null) return false;
        context.Set<T>().Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}