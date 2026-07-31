using System.Linq.Expressions;

namespace LoanManagement.API.Repositories.Interfaces
{
    /// <summary>
    /// Generic data-access contract shared by every entity repository.
    /// Keeps EF Core (DbSet/DbContext) usage out of controllers and services entirely.
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);

        /// <summary>
        /// Escape hatch for repositories that need Include()/OrderBy() chains
        /// specific to that entity. Kept internal to the Repositories project layer.
        /// </summary>
        IQueryable<T> Query();
    }
}
