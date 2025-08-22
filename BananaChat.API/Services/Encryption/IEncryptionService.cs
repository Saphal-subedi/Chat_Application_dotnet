namespace BananaChat.API.Services.Encryption;

public interface IEncryptionService
{
    string? Encrypt(string? plainText);
    string? Decrypt(string? cipherText);
    string Hash(string input);
    bool VerifyHash(string input, string hash);
}