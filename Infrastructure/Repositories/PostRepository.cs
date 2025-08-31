using Abstractions.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PostRepository(BlogDbContext context) : BaseEFRepository<PostEntity, BlogDbContext>(context),  IPostRepository
{
    public IUnitOfWork UnitOfWork => _context;

    public async Task<IEnumerable<PostEntity>> GetAllAsync(CancellationToken cancellationToken)
        => await _context.Posts.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<PostEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context.Posts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddAsync(PostEntity post, CancellationToken cancellationToken)
        => await _context.Posts.AddAsync(post, cancellationToken);

    public Task UpdateAsync(PostEntity post, CancellationToken cancellationToken)
    {
        _context.Posts.Update(post);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(PostEntity post, CancellationToken cancellationToken)
    {
        _context.Posts.Remove(post);
        return Task.CompletedTask;
    }
}

