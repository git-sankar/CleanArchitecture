namespace CleanArchitecture.Domain.Interfaces;

/// <summary>
/// Base repository interface template.
/// All repositories should inherit from this interface.
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public interface IRepository<T> where T : class
{
    Task SaveAsync(T entity);
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task DeleteAsync(T entity);
}
