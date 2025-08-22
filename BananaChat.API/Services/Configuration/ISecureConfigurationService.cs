namespace BananaChat.API.Services.Configuration;

public interface ISecureConfigurationService
{
    string GetEmailPassword();
    string GetConnectionString();
    string GetJwtSecret();
    string GetEncryptedValue(string key);
    void SetEncryptedValue(string key, string value);
}