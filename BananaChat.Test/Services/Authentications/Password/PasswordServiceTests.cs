using BananaChat.API.Services.Authentication.Password;

namespace BananaChat.Test.Services.Authentications.Password;

public class PasswordServiceTests
{
    private readonly IPasswordService _passwordService;

    public PasswordServiceTests()
    {
        _passwordService = new PasswordService();
    }

    [Fact]
    public void HashPassword_ValidPassword_ShouldReturnHash()
    {
        // Arrange
        var password = "SecurePass123!";

        // Act
        var hash = _passwordService.HashPassword(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.Equal(64, hash.Length); // SHA-256 hash is 64 characters
        Assert.Matches("^[a-f0-9]+$", hash); // Should be lowercase hex
    }

    [Fact]
    public void HashPassword_SamePassword_ShouldReturnSameHash()
    {
        // Arrange
        var password = "SecurePass123!";

        // Act
        var hash1 = _passwordService.HashPassword(password);
        var hash2 = _passwordService.HashPassword(password);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPassword_DifferentPasswords_ShouldReturnDifferentHashes()
    {
        // Arrange
        var password1 = "SecurePass123!";
        var password2 = "SecurePass124!";

        // Act
        var hash1 = _passwordService.HashPassword(password1);
        var hash2 = _passwordService.HashPassword(password2);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("password")]
    [InlineData("SecurePass123!")]
    [InlineData("123456789")]
    [InlineData("!@#$%^&*()")]
    public void VerifyPassword_ValidPassword_ShouldReturnTrue(string password)
    {
        // Arrange
        var hash = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_WrongPassword_ShouldReturnFalse()
    {
        // Arrange
        var correctPassword = "SecurePass123!";
        var wrongPassword = "WrongPassword123!";
        var hash = _passwordService.HashPassword(correctPassword);

        // Act
        var result = _passwordService.VerifyPassword(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_EmptyHash_ShouldReturnFalse()
    {
        // Arrange
        var password = "SecurePass123!";
        var emptyHash = "";

        // Act
        var result = _passwordService.VerifyPassword(password, emptyHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_NullHash_ShouldReturnFalse()
    {
        // Arrange
        var password = "SecurePass123!";
        string? nullHash = null;

        // Act
        var result = _passwordService.VerifyPassword(password, nullHash!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HashPassword_EmptyPassword_ShouldReturnHash()
    {
        // Arrange
        var password = "";

        // Act
        var hash = _passwordService.HashPassword(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.Equal(64, hash.Length);
    }

    [Fact]
    public void HashPassword_CaseSensitive_ShouldReturnDifferentHashes()
    {
        // Arrange
        var password1 = "SecurePass123!";
        var password2 = "securepass123!";

        // Act
        var hash1 = _passwordService.HashPassword(password1);
        var hash2 = _passwordService.HashPassword(password2);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }
}