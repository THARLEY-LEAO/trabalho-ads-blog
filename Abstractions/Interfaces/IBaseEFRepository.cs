
using Domain.Core;
using System.Linq.Expressions;


namespace Abstractions.Interfaces;

public interface IBaseEFRepository<TEntity> : IDisposable where TEntity : class, AggregateRoot
{
    IUnitOfWork UnitOfWork { get; }
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);

    // Métodos de consulta avançada
    IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> filter);
    Task<IQueryable<TEntity>> QueryAsync(Expression<Func<TEntity, bool>> filter);
    Task<TResult> AggregateAsync<TResult>(Func<IQueryable<TEntity>, Task<TResult>> operation);
}
