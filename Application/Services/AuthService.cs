using Abstractions.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Application.Services;

public class AuthService(IHttpContextAccessor httpContextAccessor) : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string GetUserId() =>
        User?.FindFirst("Id")?.Value ?? throw new UnauthorizedAccessException("User ID not found.");

    public string GetUserName() =>
        User?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;

    public string GetRole() =>
        User?.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
}

