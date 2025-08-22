using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Authentication.Auth;
using BananaChat.API.Services.Authentication.Email;
using BananaChat.API.Services.Authentication.Otp;
using BananaChat.API.Services.Authentication.Password;
using BananaChat.API.Services.Authentication.Jwt;
using Microsoft.Extensions.Logging;

namespace BananaChat.Test.Services.Authentications.Auth;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IPasswordService> _mockPasswordService;
    private readonly Mock<IOtpService> _mockOtpService;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly Mock<IJwtService> _mockJwtService;
    private readonly Mock<ILogger<AuthService>> _mockLogger;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockPasswordService = new Mock<IPasswordService>();
        _mockOtpService = new Mock<IOtpService>();
        _mockEmailService = new Mock<IEmailService>();
        _mockJwtService = new Mock<IJwtService>();
        _mockLogger = new Mock<ILogger<AuthService>>();

        _authService = new AuthService(
            _mockUserRepository.Object,
            _mockPasswordService.Object,
            _mockOtpService.Object,
            _mockEmailService.Object,
            _mockJwtService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_ShouldReturnSuccess()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser",
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        var hashedPassword = "hashedpassword123";

        _mockUserRepository.Setup(x => x.EmailExistsAsync(request.EmailAddress))
            .ReturnsAsync(false);
        _mockUserRepository.Setup(x => x.UsernameExistsAsync(request.Username))
            .ReturnsAsync(false);
        _mockPasswordService.Setup(x => x.HashPassword(request.Password))
            .Returns(hashedPassword);

        var createdUser = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            EmailAddress = request.EmailAddress,
            PasswordHash = hashedPassword,
            IsVerified = false,
            IsOnline = false,
            CreatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("User registered successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.NotEqual(Guid.Empty, result.Data.UserId); // Verify it's a valid GUID
        Assert.Equal(request.Username, result.Data.Username);
        Assert.Equal(request.EmailAddress, result.Data.EmailAddress);

        // Verify the user was created with correct data
        _mockUserRepository.Verify(x => x.CreateAsync(It.Is<User>(u =>
            u.Username == request.Username &&
            u.EmailAddress == request.EmailAddress &&
            u.PasswordHash == hashedPassword &&
            !u.IsDeleted &&
            !u.IsOnline &&
            !u.IsVerified)), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_EmailAlreadyExists_ShouldReturnFailure()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser",
            EmailAddress = "existing@example.com",
            Password = "SecurePass123!"
        };

        _mockUserRepository.Setup(x => x.EmailExistsAsync(request.EmailAddress))
            .ReturnsAsync(true);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Email address is already registered", result.Message);
        Assert.Contains("Email address is already registered", result.Errors);
    }

    [Fact]
    public async Task RegisterAsync_UsernameAlreadyExists_ShouldReturnFailure()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "existinguser",
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        _mockUserRepository.Setup(x => x.EmailExistsAsync(request.EmailAddress))
            .ReturnsAsync(false);
        _mockUserRepository.Setup(x => x.UsernameExistsAsync(request.Username))
            .ReturnsAsync(true);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Username is already taken", result.Message);
        Assert.Contains("Username is already taken", result.Errors);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ShouldReturnSuccessWithOtp()
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            EmailAddress = request.EmailAddress,
            PasswordHash = "hashedpassword"
        };

        var otp = "123456";

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.EmailAddress))
            .ReturnsAsync(user);
        _mockPasswordService.Setup(x => x.VerifyPassword(request.Password, user.PasswordHash))
            .Returns(true);
        _mockOtpService.Setup(x => x.GenerateOtp())
            .Returns(otp);
        _mockEmailService.Setup(x => x.SendOtpEmailAsync(user.EmailAddress, user.Username, otp))
            .ReturnsAsync(true);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data!.RequiresOtp);
        Assert.Equal(user.Id, result.Data.UserId);
        Assert.Equal(user.Username, result.Data.Username);
        Assert.Equal(user.EmailAddress, result.Data.EmailAddress);

        // Verify email was sent
        _mockEmailService.Verify(x => x.SendOtpEmailAsync(user.EmailAddress, user.Username, otp), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_InvalidEmail_ShouldReturnFailure()
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = "nonexistent@example.com",
            Password = "SecurePass123!"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.EmailAddress))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid email or password", result.Message);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ShouldReturnFailure()
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = "test@example.com",
            Password = "WrongPassword123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            EmailAddress = request.EmailAddress,
            PasswordHash = "hashedpassword"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.EmailAddress))
            .ReturnsAsync(user);
        _mockPasswordService.Setup(x => x.VerifyPassword(request.Password, user.PasswordHash))
            .Returns(false);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid email or password", result.Message);
    }

    [Fact]
    public async Task VerifyOtpAsync_ValidOtp_ShouldReturnSuccess()
    {
        // Arrange
        var email = "test@example.com";
        var otp = "123456";
        var user = new User
        {
            Id = Guid.NewGuid(),
            EmailAddress = email,
            Username = "testuser",
            IsVerified = false
        };

        var expectedToken = "valid-jwt-token";

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);
        _mockJwtService.Setup(x => x.GenerateToken(user.Id, user.Username, user.EmailAddress))
            .Returns(expectedToken);

        // First call LoginAsync to populate OTP storage
        var loginRequest = new LoginRequest { EmailAddress = email, Password = "password123" };
        await _authService.LoginAsync(loginRequest);

        var request = new VerifyOtpRequest { EmailAddress = email, Otp = otp };

        // Act
        var result = await _authService.VerifyOtpAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(user.Id, result.Data.UserId);
        Assert.Equal(user.Username, result.Data.Username);
        Assert.Equal(user.EmailAddress, result.Data.EmailAddress);
        Assert.Equal(expectedToken, result.Data.Token);

        // Verify JWT token was generated
        _mockJwtService.Verify(x => x.GenerateToken(user.Id, user.Username, user.EmailAddress), Times.Once);
    }

    [Fact]
    public async Task VerifyOtpAsync_InvalidEmail_ShouldReturnFailure()
    {
        // Arrange
        var request = new VerifyOtpRequest
        {
            EmailAddress = "nonexistent@example.com",
            Otp = "123456"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.EmailAddress))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.VerifyOtpAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid email address", result.Message);
    }

    [Fact]
    public async Task VerifyOtpAsync_NoOtpInStorage_ShouldReturnFailure()
    {
        // Arrange
        var request = new VerifyOtpRequest
        {
            EmailAddress = "test@example.com",
            Otp = "123456"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            EmailAddress = request.EmailAddress
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.EmailAddress))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.VerifyOtpAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid or expired OTP", result.Message);
    }

    [Fact]
    public async Task InitiatePasswordResetAsync_ValidEmail_ShouldReturnSuccess()
    {
        // Arrange
        var email = "test@example.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            EmailAddress = email,
            Username = "testuser"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);
        _mockEmailService.Setup(x => x.SendPasswordResetOtpEmailAsync(email, user.Username, It.IsAny<string>()))
            .ReturnsAsync(true);

        var request = new ForgotPasswordRequest { EmailAddress = email };

        // Act
        var result = await _authService.InitiatePasswordResetAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.Contains("password reset OTP has been sent", result.Message);
        _mockEmailService.Verify(x => x.SendPasswordResetOtpEmailAsync(email, user.Username, It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task InitiatePasswordResetAsync_NonExistentEmail_ShouldReturnSuccessForSecurity()
    {
        // Arrange
        var email = "nonexistent@example.com";

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync((User?)null);

        var request = new ForgotPasswordRequest { EmailAddress = email };

        // Act
        var result = await _authService.InitiatePasswordResetAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.Contains("If the email address exists", result.Message);
        _mockEmailService.Verify(x => x.SendPasswordResetOtpEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidOtp_ShouldReturnSuccess()
    {
        // Arrange
        var email = "test@example.com";
        var otp = "123456";
        var newPassword = "newpassword123";
        var user = new User
        {
            Id = Guid.NewGuid(),
            EmailAddress = email,
            Username = "testuser",
            PasswordHash = "oldhash"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);
        _mockPasswordService.Setup(x => x.HashPassword(newPassword))
            .Returns("newhash");
        _mockOtpService.Setup(x => x.GenerateOtp())
            .Returns(otp);

        // First call InitiatePasswordResetAsync to populate OTP storage
        var forgotRequest = new ForgotPasswordRequest { EmailAddress = email };
        await _authService.InitiatePasswordResetAsync(forgotRequest);

        var request = new ResetPasswordRequest
        {
            EmailAddress = email,
            Otp = otp,
            NewPassword = newPassword
        };

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        Assert.Contains("Password has been reset successfully", result.Message);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u => u.PasswordHash == "newhash")), Times.Once);
    }

    [Fact]
    public async Task ResetPasswordAsync_InvalidOtp_ShouldReturnFailure()
    {
        // Arrange
        var email = "test@example.com";
        var invalidOtp = "999999";
        var newPassword = "newpassword123";
        var user = new User
        {
            Id = Guid.NewGuid(),
            EmailAddress = email,
            Username = "testuser"
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);

        // First call InitiatePasswordResetAsync to populate OTP storage
        var forgotRequest = new ForgotPasswordRequest { EmailAddress = email };
        await _authService.InitiatePasswordResetAsync(forgotRequest);

        var request = new ResetPasswordRequest
        {
            EmailAddress = email,
            Otp = invalidOtp,
            NewPassword = newPassword
        };

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid OTP", result.Message);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_NonExistentEmail_ShouldReturnFailure()
    {
        // Arrange
        var email = "nonexistent@example.com";
        var otp = "123456";
        var newPassword = "newpassword123";

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync((User?)null);

        var request = new ResetPasswordRequest
        {
            EmailAddress = email,
            Otp = otp,
            NewPassword = newPassword
        };

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Invalid email address", result.Message);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }
}