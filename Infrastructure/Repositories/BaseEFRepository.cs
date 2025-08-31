using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public abstract class BaseEFRepository<TEntity, TContext>(TContext context) : IDisposable
where TEntity : class
where TContext : DbContext
{
    protected readonly TContext _context = context;

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _context.Set<TEntity>().ToListAsync();
    }

    public virtual async Task AddAsync(TEntity entity)
    {
        await _context.Set<TEntity>().AddAsync(entity);
    }

    public virtual void Update(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
    }

    public virtual void Remove(TEntity entity)
    {
        _context.Set<TEntity>().Remove(entity);
    }

    public virtual IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> predicate)
    {
        return _context.Set<TEntity>().Where(predicate);
    }

    public virtual async Task<TResult> AggregateAsync<TResult>(Func<IQueryable<TEntity>, Task<TResult>> operation)
    {
        return await operation(_context.Set<TEntity>());
    }
    public async Task<IQueryable<TEntity>> QueryAsync(Expression<Func<TEntity, bool>> filter)
    {
        return await Task.FromResult(_context.Set<TEntity>().Where(filter));
    }
    public void Dispose()
    {
        _context?.Dispose();
    }
}
