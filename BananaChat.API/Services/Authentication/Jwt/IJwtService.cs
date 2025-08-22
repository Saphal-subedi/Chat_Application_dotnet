using System.Security.Claims;

namespace BananaChat.API.Services.Authentication.Jwt;

public interface IJwtService
{
    string GenerateToken(Guid userId, string username, string email);
    ClaimsPrincipal? ValidateToken(string token);
    string? GetUserIdFromToken(string token);
} 