using Domain.Core;

namespace Domain.Entities;

public class PostEntity : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid AuthorId { get; private set; }
    public UserEntity Author { get; private set; }
    public void Update(string title, string content)
    {
        Title = title;
        Content = content;
    }
    public void AddAuthorId(Guid authorId)
    {
        AuthorId = authorId;
    }
}

