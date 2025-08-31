using Domain.Entities;

namespace Abstractions.Interfaces;

public interface IPostRepository : IBaseEFRepository<PostEntity>
{
    Task<IEnumerable<PostEntity>> GetAllAsync(CancellationToken cancellationToken);
    Task<PostEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(PostEntity post, CancellationToken cancellationToken);
    Task UpdateAsync(PostEntity post, CancellationToken cancellationToken);
    Task DeleteAsync(PostEntity post, CancellationToken cancellationToken);
}

