using BananaChat.API.Services.Encryption;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace BananaChat.Test.Services.Authentications.Encryption;

public class EncryptionServiceTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly IEncryptionService _encryptionService;
    private readonly string _testKey;
    private readonly string _testIv;

    public EncryptionServiceTests()
    {
        // Generate a random key and IV for each test run to ensure isolation
        using (var aes = Aes.Create())
        {
            aes.GenerateKey();
            aes.GenerateIV();
            _testKey = Convert.ToBase64String(aes.Key);
            _testIv = Convert.ToBase64String(aes.IV);
        }

        var inMemorySettings = new Dictionary<string, string> {
            {"Encryption:Key", _testKey},
            {"Encryption:IV", _testIv}
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();

        _mockConfiguration = new Mock<IConfiguration>();
        _mockConfiguration.Setup(c => c.GetSection("Encryption"))
            .Returns(configuration.GetSection("Encryption"));


        _encryptionService = new EncryptionService(_mockConfiguration.Object);
    }

    [Fact]
    public void Encrypt_WithValidPlainText_ShouldReturnEncryptedString()
    {
        // Arrange
        var plainText = "This is a secret message.";

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);

        // Assert
        Assert.NotNull(encryptedText);
        Assert.NotEqual(plainText, encryptedText);
    }

    [Fact]
    public void Decrypt_WithValidCipherText_ShouldReturnOriginalPlainText()
    {
        // Arrange
        var plainText = "This is a secret message.";
        var encryptedText = _encryptionService.Encrypt(plainText);

        // Act
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptThenDecrypt_ShouldReturnOriginalText()
    {
        // Arrange
        var originalText = "Hello, BananaChat!";

        // Act
        var encrypted = _encryptionService.Encrypt(originalText);
        var decrypted = _encryptionService.Decrypt(encrypted);

        // Assert
        Assert.Equal(originalText, decrypted);
    }

    [Fact]
    public void Decrypt_WithInvalidCipherText_ShouldReturnOriginalCipherText()
    {
        // Arrange
        var invalidCipherText = "this is not valid base64 or encrypted data";

        // Act
        var result = _encryptionService.Decrypt(invalidCipherText);

        // Assert
        Assert.Equal(invalidCipherText, result);
    }

    [Fact]
    public void Hash_WithValidInput_ShouldReturnHashedString()
    {
        // Arrange
        var input = "password123";

        // Act
        var hashed = _encryptionService.Hash(input);

        // Assert
        Assert.NotNull(hashed);
        Assert.NotEqual(input, hashed);
    }

    [Fact]
    public void VerifyHash_WithCorrectInput_ShouldReturnTrue()
    {
        // Arrange
        var input = "password123";
        var hashed = _encryptionService.Hash(input);

        // Act
        var result = _encryptionService.VerifyHash(input, hashed);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyHash_WithIncorrectInput_ShouldReturnFalse()
    {
        // Arrange
        var input = "password123";
        var incorrectInput = "wrongpassword";
        var hashed = _encryptionService.Hash(input);

        // Act
        var result = _encryptionService.VerifyHash(incorrectInput, hashed);

        // Assert
        Assert.False(result);
    }
}