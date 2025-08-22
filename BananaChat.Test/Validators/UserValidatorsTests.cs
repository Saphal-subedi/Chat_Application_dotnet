using FluentValidation.TestHelper;
using BananaChat.API.Validators;
using BananaChat.API.DTOs;

namespace BananaChat.Test.Validators;

public class UserValidatorsTests
{
    private readonly UpdateUserProfileValidator _updateUserProfileValidator;
    private readonly UserSearchValidator _userSearchValidator;
    private readonly UserOperationValidator _userOperationValidator;

    public UserValidatorsTests()
    {
        _updateUserProfileValidator = new UpdateUserProfileValidator();
        _userSearchValidator = new UserSearchValidator();
        _userOperationValidator = new UserOperationValidator();
    }

    [Fact]
    public void UpdateUserProfileValidator_ValidUsername_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new UpdateUserProfileDto { Username = "validuser123" };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void UpdateUserProfileValidator_EmptyUsername_ShouldHaveValidationError()
    {
        // Arrange
        var request = new UpdateUserProfileDto { Username = "" };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username)
            .WithErrorMessage("Username is required");
    }

    [Fact]
    public void UpdateUserProfileValidator_UsernameTooShort_ShouldHaveValidationError()
    {
        // Arrange
        var request = new UpdateUserProfileDto { Username = "ab" };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username)
            .WithErrorMessage("Username must be between 3 and 50 characters");
    }

    [Fact]
    public void UpdateUserProfileValidator_UsernameTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longUsername = new string('a', 51);
        var request = new UpdateUserProfileDto { Username = longUsername };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username)
            .WithErrorMessage("Username must be between 3 and 50 characters");
    }

    [Theory]
    [InlineData("user@name")]
    [InlineData("user-name")]
    [InlineData("user name")]
    [InlineData("user.name")]
    public void UpdateUserProfileValidator_InvalidUsernameCharacters_ShouldHaveValidationError(string username)
    {
        // Arrange
        var request = new UpdateUserProfileDto { Username = username };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Username)
            .WithErrorMessage("Username can only contain letters, numbers, and underscores");
    }

    [Theory]
    [InlineData("validuser")]
    [InlineData("user123")]
    [InlineData("user_name")]
    [InlineData("USER123")]
    public void UpdateUserProfileValidator_ValidUsernameFormats_ShouldNotHaveValidationError(string username)
    {
        // Arrange
        var request = new UpdateUserProfileDto { Username = username };

        // Act
        var result = _updateUserProfileValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public void UserSearchValidator_ValidSearch_ShouldNotHaveValidationError()
    {
        // Arrange
        var search = new UserSearchDto 
        { 
            SearchTerm = "test",
            PageSize = 20,
            PageNumber = 1
        };

        // Act
        var result = _userSearchValidator.TestValidate(search);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.SearchTerm);
        result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
        result.ShouldNotHaveValidationErrorFor(x => x.PageNumber);
    }

    [Fact]
    public void UserSearchValidator_SearchTermTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longSearchTerm = new string('a', 51);
        var search = new UserSearchDto 
        { 
            SearchTerm = longSearchTerm,
            PageSize = 20,
            PageNumber = 1
        };

        // Act
        var result = _userSearchValidator.TestValidate(search);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.SearchTerm)
            .WithErrorMessage("Search term cannot exceed 50 characters");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void UserSearchValidator_InvalidPageSize_ShouldHaveValidationError(int pageSize)
    {
        // Arrange
        var search = new UserSearchDto 
        { 
            SearchTerm = "test",
            PageSize = pageSize,
            PageNumber = 1
        };

        // Act
        var result = _userSearchValidator.TestValidate(search);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize)
            .WithErrorMessage("Page size must be between 1 and 100");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UserSearchValidator_InvalidPageNumber_ShouldHaveValidationError(int pageNumber)
    {
        // Arrange
        var search = new UserSearchDto 
        { 
            SearchTerm = "test",
            PageSize = 20,
            PageNumber = pageNumber
        };

        // Act
        var result = _userSearchValidator.TestValidate(search);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageNumber)
            .WithErrorMessage("Page number must be at least 1");
    }

    [Fact]
    public void UserOperationValidator_ValidOperation_ShouldNotHaveValidationError()
    {
        // Arrange
        var operation = new UserOperationDto 
        { 
            UserId = Guid.NewGuid(),
            Operation = "Delete"
        };

        // Act
        var result = _userOperationValidator.TestValidate(operation);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.UserId);
        result.ShouldNotHaveValidationErrorFor(x => x.Operation);
    }

    [Fact]
    public void UserOperationValidator_EmptyUserId_ShouldHaveValidationError()
    {
        // Arrange
        var operation = new UserOperationDto 
        { 
            UserId = Guid.Empty,
            Operation = "Delete"
        };

        // Act
        var result = _userOperationValidator.TestValidate(operation);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage("User ID is required");
    }

    [Fact]
    public void UserOperationValidator_EmptyOperation_ShouldHaveValidationError()
    {
        // Arrange
        var operation = new UserOperationDto 
        { 
            UserId = Guid.NewGuid(),
            Operation = ""
        };

        // Act
        var result = _userOperationValidator.TestValidate(operation);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Operation)
            .WithErrorMessage("Operation is required");
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("delete")]
    [InlineData("DELETE")]
    [InlineData("Update")]
    [InlineData("")]
    public void UserOperationValidator_InvalidOperation_ShouldHaveValidationError(string operationType)
    {
        // Arrange
        var operation = new UserOperationDto 
        { 
            UserId = Guid.NewGuid(),
            Operation = operationType
        };

        // Act
        var result = _userOperationValidator.TestValidate(operation);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Operation)
            .WithErrorMessage("Operation must be either 'Delete', 'Deactivate', or 'Reactivate'");
    }

    [Theory]
    [InlineData("Delete")]
    [InlineData("Deactivate")]
    [InlineData("Reactivate")]
    public void UserOperationValidator_ValidOperations_ShouldNotHaveValidationError(string operationType)
    {
        // Arrange
        var operation = new UserOperationDto 
        { 
            UserId = Guid.NewGuid(),
            Operation = operationType
        };

        // Act
        var result = _userOperationValidator.TestValidate(operation);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Operation);
    }
} 