namespace BananaChat.API.Services.Authentication.Email;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = false);
    Task<bool> SendOtpEmailAsync(string to, string username, string otp);
    Task<bool> SendWelcomeEmailAsync(string to, string username);
    Task<bool> SendPasswordResetEmailAsync(string to, string username, string resetToken);
    Task<bool> SendPasswordResetOtpEmailAsync(string to, string username, string otp);
}