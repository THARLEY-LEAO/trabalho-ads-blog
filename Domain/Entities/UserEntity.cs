using Domain.Core;
using Domain.Enums;

namespace Domain.Entities;

public class UserEntity : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public RoleEnum Role { get; private set; }
    public ICollection<PostEntity> Posts { get; private set; }
}

