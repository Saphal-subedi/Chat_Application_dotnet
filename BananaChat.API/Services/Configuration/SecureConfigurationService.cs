using BananaChat.API.Services.Encryption;

namespace BananaChat.API.Services.Configuration;

public class SecureConfigurationService : ISecureConfigurationService
{
    private readonly IConfiguration _configuration;
    private readonly IEncryptionService _encryptionService;

    public SecureConfigurationService(IConfiguration configuration, IEncryptionService encryptionService)
    {
        _configuration = configuration;
        _encryptionService = encryptionService;
    }

    public string GetEmailPassword()
    {
        var encryptedPassword = _configuration["EmailSettings:Password"];
        return _encryptionService.Decrypt(encryptedPassword ?? string.Empty) ?? string.Empty;
    }

    public string GetConnectionString()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        return _encryptionService.Decrypt(connectionString ?? string.Empty) ?? string.Empty;
    }

    public string GetJwtSecret()
    {
        var jwtSecret = _configuration["Jwt:Secret"];
        return _encryptionService.Decrypt(jwtSecret ?? string.Empty) ?? string.Empty;
    }

    public string GetEncryptedValue(string key)
    {
        var value = _configuration[key];
        return _encryptionService.Decrypt(value ?? string.Empty) ?? string.Empty;
    }

    public void SetEncryptedValue(string key, string value)
    {
        var encryptedValue = _encryptionService.Encrypt(value);
        // Note: This would need to be implemented with a configuration provider that supports writing
        // For now, we'll just return the encrypted value
        throw new NotImplementedException("Setting encrypted values requires a writable configuration provider");
    }
}