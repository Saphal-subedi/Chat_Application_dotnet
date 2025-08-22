using System.Security.Cryptography;
using System.Text;

namespace BananaChat.API.Services.Authentication.Password;

public class PasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hashedBytes).ToLower();
    }

    public bool VerifyPassword(string password, string hash)
    {
        var passwordHash = HashPassword(password);
        return passwordHash.Equals(hash, StringComparison.OrdinalIgnoreCase);
    }
}