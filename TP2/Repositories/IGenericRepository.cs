using System.Linq.Expressions;

namespace TP2.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        // Get all entities
        Task<IEnumerable<T>> GetAllAsync();

        // Get entity by ID
        Task<T?> GetByIdAsync(int id);

        // Find entities by condition
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Get single entity by condition
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        // Check if any entity matches condition
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        // Count entities
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        // Add entity
        Task<T> AddAsync(T entity);

        // Add multiple entities
        Task AddRangeAsync(IEnumerable<T> entities);

        // Update entity
        Task UpdateAsync(T entity);

        // Update multiple entities
        Task UpdateRangeAsync(IEnumerable<T> entities);

        // Delete entity
        Task DeleteAsync(T entity);

        // Delete entity by ID
        Task<bool> DeleteByIdAsync(int id);

        // Delete multiple entities
        Task DeleteRangeAsync(IEnumerable<T> entities);
    }
}

