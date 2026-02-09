namespace Domain.Repositories;

public interface IBaseCommandRepository<in T>
{
    Task<bool> AddAsync(T entity, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}