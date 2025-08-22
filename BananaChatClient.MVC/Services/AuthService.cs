using BananaChatClient.MVC.Models;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace BananaChatClient.MVC.Services;

public class AuthService : IAuthService
{
    private readonly IApiService _apiService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IApiService apiService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuthService> logger)
    {
        _apiService = apiService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<ApiResponse<RegisterResponse>?> RegisterAsync(RegisterViewModel model)
    {
        var request = new
        {
            model.Username,
            model.EmailAddress,
            model.Password
        };

        return await _apiService.PostAsync<ApiResponse<RegisterResponse>>("/api/auth/register", request);
    }

    public async Task<ApiResponse<LoginResponse>?> LoginAsync(LoginViewModel model)
    {
        var request = new
        {
            model.EmailAddress,
            model.Password
        };

        return await _apiService.PostAsync<ApiResponse<LoginResponse>>("/api/auth/login", request);
    }

    public async Task<ApiResponse<VerifyOtpResponse>?> VerifyOtpAsync(VerifyOtpViewModel model)
    {
        var request = new
        {
            model.EmailAddress,
            model.Otp
        };

        var response = await _apiService.PostAsync<ApiResponse<VerifyOtpResponse>>("/api/auth/verify-otp", request);

        if (response?.Success == true && response.Data != null)
        {
            await SetTokenAsync(response.Data.Token);
        }

        return response;
    }

    public async Task<ApiResponse<bool>?> ForgotPasswordAsync(ForgotPasswordViewModel model)
    {
        var request = new
        {
            model.EmailAddress
        };

        return await _apiService.PostAsync<ApiResponse<bool>>("/api/auth/forgot-password", request);
    }

    public async Task<ApiResponse<bool>?> ResetPasswordAsync(ResetPasswordViewModel model)
    {
        var request = new
        {
            model.EmailAddress,
            model.Otp,
            model.NewPassword
        };

        return await _apiService.PostAsync<ApiResponse<bool>>("/api/auth/reset-password", request);
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }

    public Task<string?> GetTokenAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.FromResult<string?>(null);

        // Try to get token from session first
        var sessionToken = httpContext.Session.GetString("AuthToken");
        if (!string.IsNullOrEmpty(sessionToken))
        {
            return Task.FromResult<string?>(sessionToken);
        }

        // Fallback to claims
        var tokenClaim = httpContext.User.FindFirst("Token")?.Value;
        return Task.FromResult(tokenClaim);
    }

    public Task SetTokenAsync(string token)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.CompletedTask;

        httpContext.Session.SetString("AuthToken", token);
        return Task.CompletedTask;
    }

    public Task ClearTokenAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.CompletedTask;

        httpContext.Session.Remove("AuthToken");
        return Task.CompletedTask;
    }

    public Task<Guid?> GetCurrentUserIdAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.FromResult<Guid?>(null);

        var userIdClaim = httpContext.User.FindFirst("UserId")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Task.FromResult<Guid?>(null);
        }

        return Task.FromResult<Guid?>(userId);
    }

    public Task<string?> GetCurrentUsernameAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.FromResult<string?>(null);

        var username = httpContext.User.FindFirst("Username")?.Value;
        return Task.FromResult(username);
    }

    public async Task CreateAuthenticationTicketAsync(VerifyOtpResponse userData)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        var claims = new List<Claim>
        {
            new Claim("UserId", userData.UserId.ToString()),
            new Claim("Username", userData.Username),
            new Claim("Email", userData.EmailAddress),
            new Claim("Token", userData.Token)
        };

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync("Cookies", principal);
    }
}