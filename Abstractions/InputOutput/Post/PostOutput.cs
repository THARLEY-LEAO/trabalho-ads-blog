namespace Abstractions.InputOutput.Post;

public record PostOutput(Guid Id, string Title, string Content, DateTime CreatedAt, Guid AuthorId);

