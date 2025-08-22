using System.Security.Cryptography;

namespace BananaChat.API.Services.Authentication.Otp;

public class OtpService : IOtpService
{
    private const int OtpLength = 6;
    private const int OtpExpirationMinutes = 5;

    public string GenerateOtp()
    {
        // Generate a cryptographically secure random number between 0 and 999,999
        var randomNumber = RandomNumberGenerator.GetInt32(0, 1000000);
        
        // Format the number as a 6-digit string with leading zeros
        return randomNumber.ToString($"D{OtpLength}");
    }

    public bool IsOtpExpired(DateTime otpCreatedAt)
    {
        return DateTime.UtcNow > otpCreatedAt.AddMinutes(OtpExpirationMinutes);
    }
}