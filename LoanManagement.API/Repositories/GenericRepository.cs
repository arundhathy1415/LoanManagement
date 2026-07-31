using System.Linq.Expressions;
using LoanManagement.API.Data;
using LoanManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Repositories
{
    /// <summary>
    /// EF Core implementation of IGenericRepository&lt;T&gt;.
    /// This is the ONLY place that talks to DbSet&lt;T&gt; directly for basic operations.
    /// SaveChanges is intentionally NOT here - it belongs to the Unit of Work,
    /// so a single business operation spanning multiple repositories commits atomically.
    /// </summary>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id) => await DbSet.FindAsync(id);

        public async Task<List<T>> GetAllAsync() => await DbSet.ToListAsync();

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await DbSet.Where(predicate).ToListAsync();

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
            => await DbSet.FirstOrDefaultAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
            => await DbSet.AnyAsync(predicate);

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
            => predicate == null ? await DbSet.CountAsync() : await DbSet.CountAsync(predicate);

        public async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

        public void Update(T entity) => DbSet.Update(entity);

        public void Remove(T entity) => DbSet.Remove(entity);

        public IQueryable<T> Query() => DbSet.AsQueryable();
    }
}
