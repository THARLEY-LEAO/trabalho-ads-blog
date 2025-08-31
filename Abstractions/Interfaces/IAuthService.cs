namespace Abstractions.Interfaces;

public interface IAuthService
{
    public string GetUserId();

    public string GetUserName();

    public string GetRole();
}
