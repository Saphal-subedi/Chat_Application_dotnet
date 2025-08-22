using FluentValidation.TestHelper;
using BananaChat.API.DTOs;
using BananaChat.API.Validators;

namespace BananaChat.Test.Validators;

public class AuthValidatorsTests
{
    private readonly RegisterRequestValidator _registerValidator;
    private readonly LoginRequestValidator _loginValidator;
    private readonly VerifyOtpRequestValidator _otpValidator;

    public AuthValidatorsTests()
    {
        _registerValidator = new RegisterRequestValidator();
        _loginValidator = new LoginRequestValidator();
        _otpValidator = new VerifyOtpRequestValidator();
    }

    [Fact]
    public void RegisterRequest_ValidData_ShouldPassValidation()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser123",
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("user@name")]
    [InlineData("user name")]
    public void RegisterRequest_InvalidUsername_ShouldFailValidation(string username)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = username,
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void RegisterRequest_UsernameTooLong_ShouldFailValidation()
    {
        // Arrange
        var longUsername = new string('a', 51); // 51 characters
        var request = new RegisterRequest
        {
            Username = longUsername,
            EmailAddress = "test@example.com",
            Password = "SecurePass123!"
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    [InlineData("@example.com")]
    public void RegisterRequest_InvalidEmail_ShouldFailValidation(string email)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser123",
            EmailAddress = email,
            Password = "SecurePass123!"
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.EmailAddress);
    }

    [Fact]
    public void RegisterRequest_EmailTooLong_ShouldFailValidation()
    {
        // Arrange
        var longEmail = new string('a', 250) + "@example.com"; // 261 characters (exceeds 254 limit)
        var request = new RegisterRequest
        {
            Username = "testuser123",
            EmailAddress = longEmail,
            Password = "SecurePass123!"
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.EmailAddress);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("12345")] // Less than 6 characters
    public void RegisterRequest_InvalidPassword_ShouldFailValidation(string password)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser123",
            EmailAddress = "test@example.com",
            Password = password
        };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void LoginRequest_ValidData_ShouldPassValidation()
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = "test@example.com",
            Password = "anypassword"
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    public void LoginRequest_InvalidEmail_ShouldFailValidation(string email)
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = email,
            Password = "anypassword"
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.EmailAddress);
    }

    [Fact]
    public void LoginRequest_EmptyPassword_ShouldFailValidation()
    {
        // Arrange
        var request = new LoginRequest
        {
            EmailAddress = "test@example.com",
            Password = ""
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void VerifyOtpRequest_ValidData_ShouldPassValidation()
    {
        // Arrange
        var request = new VerifyOtpRequest
        {
            EmailAddress = "test@example.com",
            Otp = "123456"
        };

        // Act
        var result = _otpValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    public void VerifyOtpRequest_InvalidEmail_ShouldFailValidation(string email)
    {
        // Arrange
        var request = new VerifyOtpRequest
        {
            EmailAddress = email,
            Otp = "123456"
        };

        // Act
        var result = _otpValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.EmailAddress);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12345a")]
    [InlineData("abcdef")]
    public void VerifyOtpRequest_InvalidOtp_ShouldFailValidation(string otp)
    {
        // Arrange
        var request = new VerifyOtpRequest
        {
            EmailAddress = "test@example.com",
            Otp = otp
        };

        // Act
        var result = _otpValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Otp);
    }
} 