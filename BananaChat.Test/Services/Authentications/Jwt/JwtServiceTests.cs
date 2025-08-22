using BananaChat.API.Services.Authentication.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BananaChat.Test.Services.Authentications.Jwt;

public class JwtServiceTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<JwtService>> _mockLogger;
    private readonly JwtService _jwtService;

    public JwtServiceTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<JwtService>>();

        // Setup JWT configuration using direct key access
        _mockConfiguration.Setup(x => x["Jwt:Secret"]).Returns("your-super-secret-jwt-key-that-is-at-least-32-characters-long");
        _mockConfiguration.Setup(x => x["Jwt:Issuer"]).Returns("BananaChat");
        _mockConfiguration.Setup(x => x["Jwt:Audience"]).Returns("BananaChatUsers");
        _mockConfiguration.Setup(x => x["Jwt:ExpiryInMinutes"]).Returns("60");

        _jwtService = new JwtService(_mockConfiguration.Object, _mockLogger.Object);
    }

    [Fact]
    public void GenerateToken_ValidUserData_ShouldReturnValidToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var username = "testuser";
        var email = "test@example.com";

        // Act
        var token = _jwtService.GenerateToken(userId, username, email);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        Assert.Contains(".", token); // JWT tokens have 3 parts separated by dots
    }

    [Fact]
    public void GenerateToken_DifferentUsers_ShouldReturnDifferentTokens()
    {
        // Arrange
        var user1 = (Guid.NewGuid(), "user1", "user1@example.com");
        var user2 = (Guid.NewGuid(), "user2", "user2@example.com");

        // Act
        var token1 = _jwtService.GenerateToken(user1.Item1, user1.Item2, user1.Item3);
        var token2 = _jwtService.GenerateToken(user2.Item1, user2.Item2, user2.Item3);

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void ValidateToken_ValidToken_ShouldReturnClaimsPrincipal()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var username = "testuser";
        var email = "test@example.com";
        var token = _jwtService.GenerateToken(userId, username, email);

        // Act
        var principal = _jwtService.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.Equal(userId.ToString(), principal.FindFirst("UserId")?.Value);
        Assert.Equal(username, principal.FindFirst("Username")?.Value);
        Assert.Equal(email, principal.FindFirst("Email")?.Value);
    }

    [Fact]
    public void ValidateToken_InvalidToken_ShouldReturnNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var principal = _jwtService.ValidateToken(invalidToken);

        // Assert
        Assert.Null(principal);
    }

    [Fact]
    public void ValidateToken_EmptyToken_ShouldReturnNull()
    {
        // Arrange
        var emptyToken = "";

        // Act
        var principal = _jwtService.ValidateToken(emptyToken);

        // Assert
        Assert.Null(principal);
    }

    [Fact]
    public void GetUserIdFromToken_ValidToken_ShouldReturnUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var username = "testuser";
        var email = "test@example.com";
        var token = _jwtService.GenerateToken(userId, username, email);

        // Act
        var extractedUserId = _jwtService.GetUserIdFromToken(token);

        // Assert
        Assert.NotNull(extractedUserId);
        Assert.Equal(userId.ToString(), extractedUserId);
    }

    [Fact]
    public void GetUserIdFromToken_InvalidToken_ShouldReturnNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var extractedUserId = _jwtService.GetUserIdFromToken(invalidToken);

        // Assert
        Assert.Null(extractedUserId);
    }

    [Fact]
    public void GenerateToken_MissingJwtSecret_ShouldThrowException()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<JwtService>>();

        // Setup configuration with missing secret
        mockConfig.Setup(x => x["Jwt:Secret"]).Returns((string?)null);
        mockConfig.Setup(x => x["Jwt:Issuer"]).Returns("BananaChat");
        mockConfig.Setup(x => x["Jwt:Audience"]).Returns("BananaChatUsers");
        mockConfig.Setup(x => x["Jwt:ExpiryInMinutes"]).Returns("60");

        var jwtService = new JwtService(mockConfig.Object, mockLogger.Object);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            jwtService.GenerateToken(Guid.NewGuid(), "testuser", "test@example.com"));

        Assert.Equal("JWT secret is not configured", exception.Message);
    }

    [Fact]
    public void ValidateToken_MissingJwtSecret_ShouldReturnNull()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<JwtService>>();

        // Setup configuration with missing secret
        mockConfig.Setup(x => x["Jwt:Secret"]).Returns((string?)null);
        mockConfig.Setup(x => x["Jwt:Issuer"]).Returns("BananaChat");
        mockConfig.Setup(x => x["Jwt:Audience"]).Returns("BananaChatUsers");

        var jwtService = new JwtService(mockConfig.Object, mockLogger.Object);

        // Act
        var principal = jwtService.ValidateToken("any.token.here");

        // Assert
        Assert.Null(principal);
    }
} 