using BananaChatClient.MVC.Models;

namespace BananaChatClient.MVC.Services;

public interface IAuthService
{
    Task<ApiResponse<RegisterResponse>?> RegisterAsync(RegisterViewModel model);
    Task<ApiResponse<LoginResponse>?> LoginAsync(LoginViewModel model);
    Task<ApiResponse<VerifyOtpResponse>?> VerifyOtpAsync(VerifyOtpViewModel model);
    Task<ApiResponse<bool>?> ForgotPasswordAsync(ForgotPasswordViewModel model);
    Task<ApiResponse<bool>?> ResetPasswordAsync(ResetPasswordViewModel model);
    Task<bool> IsAuthenticatedAsync();
    Task<string?> GetTokenAsync();
    Task SetTokenAsync(string token);
    Task ClearTokenAsync();
    Task<Guid?> GetCurrentUserIdAsync();
    Task<string?> GetCurrentUsernameAsync();
    Task CreateAuthenticationTicketAsync(VerifyOtpResponse userData);
} 