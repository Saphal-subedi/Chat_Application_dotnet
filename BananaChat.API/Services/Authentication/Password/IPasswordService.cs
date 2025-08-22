namespace BananaChat.API.Services.Authentication.Password;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
