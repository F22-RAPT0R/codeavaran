using Domain;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories.Base;

public class BaseQueryRepository<T>(AppDbContext context) : IBaseQueryRepository<T> where T : BaseEntity
{
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await context.Set<T>().FirstOrDefaultAsync(e=>e.Id == id, cancellationToken: cancellationToken);
        return item;    
    }

    public virtual async Task<ICollection<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await context.Set<T>().ToListAsync(cancellationToken: cancellationToken);
        return items;    
    }
}