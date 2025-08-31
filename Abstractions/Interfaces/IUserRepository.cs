using Domain.Entities;

namespace Abstractions.Interfaces;

public interface IUserRepository : IBaseEFRepository<UserEntity>
{
    Task<UserEntity?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(UserEntity user, CancellationToken cancellationToken);
}

