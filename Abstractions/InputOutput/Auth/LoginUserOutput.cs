namespace Abstractions.InputOutput.Auth;

public record LoginUserOutput(Guid UserId, string Token);
