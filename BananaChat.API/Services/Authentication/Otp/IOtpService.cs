namespace BananaChat.API.Services.Authentication.Otp;

public interface IOtpService
{
    string GenerateOtp();
    bool IsOtpExpired(DateTime otpCreatedAt);
}
