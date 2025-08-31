namespace Abstractions.InputOutput.Post;

public record UpdatePostInput(Guid Id, string Title, string Content);

