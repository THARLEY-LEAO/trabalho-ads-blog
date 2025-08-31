using Abstractions.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(BlogDbContext context) : BaseEFRepository<UserEntity, BlogDbContext>(context), IUserRepository
{
    public IUnitOfWork UnitOfWork => _context;

    public async Task<UserEntity?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        => await _context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public async Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task AddAsync(UserEntity user, CancellationToken cancellationToken)
        => await _context.Users.AddAsync(user, cancellationToken);
}

