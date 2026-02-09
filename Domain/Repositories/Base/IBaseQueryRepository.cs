namespace Domain.Repositories;

public interface IBaseQueryRepository<T>
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ICollection<T>> GetAllAsync(CancellationToken cancellationToken);
}