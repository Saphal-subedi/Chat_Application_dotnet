using BananaChat.API.Services.Encryption;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BananaChat.Test.Services.Encryption;

public class EncryptionServiceTests
{
    private readonly IConfiguration _configuration;
    private readonly EncryptionService _encryptionService;

    public EncryptionServiceTests()
    {
        // Create test configuration with proper Base64-encoded encryption keys
        var configValues = new Dictionary<string, string?>
        {
            ["Encryption:Key"] = "uvFZIxFX9qHe68/JzTVJsdxj2f/+J342Z4nmHIvno1o=", // 32 bytes Base64
            ["Encryption:IV"] = "WqfbXyJOpmawRaoe01sb3g==" // 16 bytes Base64
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        _encryptionService = new EncryptionService(_configuration);
    }

    [Fact]
    public void Encrypt_ValidText_ShouldReturnEncryptedString()
    {
        // Arrange
        var plainText = "Hello, this is a test message!";

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);

        // Assert
        Assert.NotNull(encryptedText);
        Assert.NotEqual(plainText, encryptedText);
        Assert.True(encryptedText.Length > plainText.Length); // Encrypted text should be longer
    }

    [Fact]
    public void Decrypt_ValidEncryptedText_ShouldReturnOriginalText()
    {
        // Arrange
        var plainText = "Hello, this is a test message!";
        var encryptedText = _encryptionService.Encrypt(plainText);

        // Act
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptDecrypt_EmptyString_ShouldHandleGracefully()
    {
        // Arrange
        var plainText = "";

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptDecrypt_NullString_ShouldHandleGracefully()
    {
        // Arrange
        string? plainText = null;

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptDecrypt_LongText_ShouldWorkCorrectly()
    {
        // Arrange
        var plainText = new string('A', 1000); // 1000 character string

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptDecrypt_SpecialCharacters_ShouldWorkCorrectly()
    {
        // Arrange
        var plainText = "Hello! @#$%^&*()_+-=[]{}|;':\",./<>?`~ 你好世界 🌍";

        // Act
        var encryptedText = _encryptionService.Encrypt(plainText);
        var decryptedText = _encryptionService.Decrypt(encryptedText);

        // Assert
        Assert.Equal(plainText, decryptedText);
    }

    [Fact]
    public void EncryptDecrypt_MultipleCalls_ShouldProduceSameEncryptedText()
    {
        // Arrange
        var plainText = "Same text, same encryption";

        // Act
        var encryptedText1 = _encryptionService.Encrypt(plainText);
        var encryptedText2 = _encryptionService.Encrypt(plainText);

        // Assert
        Assert.Equal(encryptedText1, encryptedText2); // Should be same due to fixed IV for deterministic encryption
    }

    [Fact]
    public void Decrypt_InvalidEncryptedText_ShouldReturnOriginalText()
    {
        // Arrange
        var invalidEncryptedText = "This is not a valid encrypted text";

        // Act
        var decryptedText = _encryptionService.Decrypt(invalidEncryptedText);

        // Assert
        Assert.Equal(invalidEncryptedText, decryptedText); // Should return original on failure
    }

    [Fact]
    public void Hash_ValidInput_ShouldReturnHash()
    {
        // Arrange
        var input = "test password";

        // Act
        var hash = _encryptionService.Hash(input);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEqual(input, hash);
        Assert.True(hash.Length > 0);
    }

    [Fact]
    public void Hash_SameInput_ShouldReturnSameHash()
    {
        // Arrange
        var input = "test password";

        // Act
        var hash1 = _encryptionService.Hash(input);
        var hash2 = _encryptionService.Hash(input);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void Hash_DifferentInputs_ShouldReturnDifferentHashes()
    {
        // Arrange
        var input1 = "password1";
        var input2 = "password2";

        // Act
        var hash1 = _encryptionService.Hash(input1);
        var hash2 = _encryptionService.Hash(input2);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void VerifyHash_ValidHash_ShouldReturnTrue()
    {
        // Arrange
        var input = "test password";
        var hash = _encryptionService.Hash(input);

        // Act
        var isValid = _encryptionService.VerifyHash(input, hash);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void VerifyHash_InvalidHash_ShouldReturnFalse()
    {
        // Arrange
        var input = "test password";
        var wrongHash = "wrong_hash";

        // Act
        var isValid = _encryptionService.VerifyHash(input, wrongHash);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void VerifyHash_DifferentInput_ShouldReturnFalse()
    {
        // Arrange
        var input1 = "password1";
        var input2 = "password2";
        var hash = _encryptionService.Hash(input1);

        // Act
        var isValid = _encryptionService.VerifyHash(input2, hash);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void Constructor_WithoutConfiguration_ShouldGenerateKeys()
    {
        // Arrange & Act
        var emptyConfig = new ConfigurationBuilder().Build();
        var encryptionService = new EncryptionService(emptyConfig);

        // Assert
        Assert.NotNull(encryptionService);
        
        // Test that it can encrypt and decrypt
        var testText = "Test message";
        var encrypted = encryptionService.Encrypt(testText);
        var decrypted = encryptionService.Decrypt(encrypted);
        
        Assert.Equal(testText, decrypted);
    }
} 