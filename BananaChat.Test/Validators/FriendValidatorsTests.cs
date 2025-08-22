using FluentValidation.TestHelper;
using BananaChat.API.Validators;
using BananaChat.API.DTOs;

namespace BananaChat.Test.Validators;

public class FriendValidatorsTests
{
    private readonly SendFriendRequestValidator _sendFriendRequestValidator;
    private readonly UpdateFriendRequestValidator _updateFriendRequestValidator;

    public FriendValidatorsTests()
    {
        _sendFriendRequestValidator = new SendFriendRequestValidator();
        _updateFriendRequestValidator = new UpdateFriendRequestValidator();
    }

    [Fact]
    public void SendFriendRequestValidator_ValidEmail_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new SendFriendRequestDto { ReceiverEmail = "test@example.com" };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.ReceiverEmail);
    }

    [Fact]
    public void SendFriendRequestValidator_EmptyEmail_ShouldHaveValidationError()
    {
        // Arrange
        var request = new SendFriendRequestDto { ReceiverEmail = "" };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ReceiverEmail)
            .WithErrorMessage("Receiver email is required");
    }

    [Fact]
    public void SendFriendRequestValidator_NullEmail_ShouldHaveValidationError()
    {
        // Arrange
        var request = new SendFriendRequestDto { ReceiverEmail = null! };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ReceiverEmail)
            .WithErrorMessage("Receiver email is required");
    }

    [Fact]
    public void SendFriendRequestValidator_InvalidEmailFormat_ShouldHaveValidationError()
    {
        // Arrange
        var request = new SendFriendRequestDto { ReceiverEmail = "invalid-email" };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ReceiverEmail)
            .WithErrorMessage("Invalid email format");
    }

    [Fact]
    public void SendFriendRequestValidator_EmailTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longEmail = new string('a', 90) + "@example.com";
        var request = new SendFriendRequestDto { ReceiverEmail = longEmail };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ReceiverEmail)
            .WithErrorMessage("Email cannot exceed 100 characters");
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("user.name@example.com")]
    [InlineData("user+tag@example.co.uk")]
    public void SendFriendRequestValidator_ValidEmailFormats_ShouldNotHaveValidationError(string email)
    {
        // Arrange
        var request = new SendFriendRequestDto { ReceiverEmail = email };

        // Act
        var result = _sendFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.ReceiverEmail);
    }

    [Fact]
    public void UpdateFriendRequestValidator_ValidRequest_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.NewGuid(), 
            Status = "Accepted" 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.RequestId);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void UpdateFriendRequestValidator_EmptyRequestId_ShouldHaveValidationError()
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.Empty, 
            Status = "Accepted" 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RequestId)
            .WithErrorMessage("Request ID is required");
    }

    [Fact]
    public void UpdateFriendRequestValidator_EmptyStatus_ShouldHaveValidationError()
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.NewGuid(), 
            Status = "" 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Status)
            .WithErrorMessage("Status is required");
    }

    [Fact]
    public void UpdateFriendRequestValidator_NullStatus_ShouldHaveValidationError()
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.NewGuid(), 
            Status = null! 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Status)
            .WithErrorMessage("Status is required");
    }

    [Theory]
    [InlineData("Pending")]
    [InlineData("Invalid")]
    [InlineData("")]
    [InlineData("accepted")]
    [InlineData("REJECTED")]
    public void UpdateFriendRequestValidator_InvalidStatus_ShouldHaveValidationError(string status)
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.NewGuid(), 
            Status = status 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Status)
            .WithErrorMessage("Status must be either 'Accepted' or 'Rejected'");
    }

    [Theory]
    [InlineData("Accepted")]
    [InlineData("Rejected")]
    public void UpdateFriendRequestValidator_ValidStatus_ShouldNotHaveValidationError(string status)
    {
        // Arrange
        var request = new UpdateFriendRequestDto 
        { 
            RequestId = Guid.NewGuid(), 
            Status = status 
        };

        // Act
        var result = _updateFriendRequestValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }
} 