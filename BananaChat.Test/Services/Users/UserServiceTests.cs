using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BananaChat.Test.Services.Users;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<ILogger<UserService>> _mockLogger;
    private readonly UserService _userService;
    private readonly BananaChatDbContext _context;

    public UserServiceTests()
    {
        // Create in-memory database for testing with transaction warnings suppressed
        var options = new DbContextOptionsBuilder<BananaChatDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new BananaChatDbContext(options);
        _mockUserRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<UserService>>();

        _userService = new UserService(_context, _mockUserRepository.Object, _mockLogger.Object);
    }

    //private async Task CleanupDatabase()
    //{
    //    _context.Users.RemoveRange(_context.Users);
    //    _context.Friends.RemoveRange(_context.Friends);
    //    _context.FriendRequests.RemoveRange(_context.FriendRequests);
    //    await _context.SaveChangesAsync();
    //}

    [Fact]
    public async Task GetUserProfileAsync_ValidUserId_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsVerified = true,
            IsOnline = true,
            LastSeen = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserProfileAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(userId, result.Data.Id);
        Assert.Equal("testuser", result.Data.Username);
        Assert.Equal("test@example.com", result.Data.EmailAddress);
        Assert.True(result.Data.IsVerified);
        Assert.True(result.Data.IsOnline);
    }

    [Fact]
    public async Task GetUserProfileAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetUserProfileAsync(userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "oldusername",
            EmailAddress = "test@example.com",
            IsVerified = true,
            IsOnline = true
        };

        var request = new UpdateUserProfileDto { Username = "newusername" };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UsernameExistsAsync(request.Username))
            .ReturnsAsync(false);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.UpdateUserProfileAsync(userId, request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("newusername", result.Data.Username);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u => u.Username == "newusername")), Times.Once);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserProfileDto { Username = "newusername" };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.UpdateUserProfileAsync(userId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_UsernameTaken_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "oldusername",
            EmailAddress = "test@example.com"
        };

        var request = new UpdateUserProfileDto { Username = "takenusername" };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UsernameExistsAsync(request.Username))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateUserProfileAsync(userId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Username is already taken", result.Message);
    }

    [Fact]
    public async Task DeleteUserAsync_ValidUser_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsDeleted = false
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.DeleteUserAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
            u.IsDeleted && u.IsOnline == false)), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeleteUserAsync(userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task DeactivateUserAsync_ValidUser_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsOnline = true,
            IsVerified = true
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.DeactivateUserAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
            !u.IsOnline && !u.IsVerified)), Times.Once);
    }

    [Fact]
    public async Task DeactivateUserAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeactivateUserAsync(userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task ReactivateUserAsync_ValidUser_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            IsVerified = false
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.ReactivateUserAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
            !u.IsDeleted && u.IsVerified)), Times.Once);
    }

    [Fact]
    public async Task ReactivateUserAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.ReactivateUserAsync(userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task SetUserOnlineStatusAsync_SetOnline_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsOnline = false
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.SetUserOnlineStatusAsync(userId, true);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u => u.IsOnline)), Times.Once);
    }

    [Fact]
    public async Task SetUserOnlineStatusAsync_SetOffline_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            EmailAddress = "test@example.com",
            IsOnline = true
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.SetUserOnlineStatusAsync(userId, false);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.Is<User>(u =>
            !u.IsOnline && u.LastSeen.HasValue)), Times.Once);
    }

    [Fact]
    public async Task SetUserOnlineStatusAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.SetUserOnlineStatusAsync(userId, true);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User not found", result.Message);
    }

    [Fact]
    public async Task GetUsersListAsync_ValidSearch_ReturnsSuccess()
    {
        // Arrange
        var search = new UserSearchDto
        {
            SearchTerm = "test",
            PageNumber = 1,
            PageSize = 10
        };

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser1",
                EmailAddress = "test1@example.com",
                IsOnline = true,
                LastSeen = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser2",
                EmailAddress = "test2@example.com",
                IsOnline = false,
                LastSeen = DateTime.UtcNow.AddHours(-2),
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            }
        };

        // Add users to in-memory database
        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUsersListAsync(search);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Count());
        var userList = result.Data.ToList();
        Assert.Equal("testuser1", userList[0].Username);
        Assert.Equal("test1@example.com", userList[0].EmailAddress);
        Assert.True(userList[0].IsOnline);
    }

    [Fact]
    public async Task GetUsersListAsync_EmptySearch_ReturnsAllUsers()
    {
        // Arrange
        var search = new UserSearchDto
        {
            SearchTerm = "",
            PageNumber = 1,
            PageSize = 10
        };

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Username = "user1",
                EmailAddress = "user1@example.com",
                IsOnline = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            }
        };

        // Add users to in-memory database
        await _context.Users.AddRangeAsync(users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUsersListAsync(search);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetUserSummaryAsync_EmptyDatabase_ReturnsZeroCounts()
    {
        // Arrange - Test with empty database to verify basic functionality
        // Clear any existing data
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserSummaryAsync();

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(0, result.Data.TotalUsers);
        Assert.Equal(0, result.Data.OnlineUsers);
        Assert.Equal(0, result.Data.VerifiedUsers);
        Assert.Equal(0, result.Data.DeletedUsers);
    }

    [Fact]
    public async Task GetUserSummaryAsync_SingleUser_ReturnsCorrectCounts()
    {
        // Arrange - Test with a single user to avoid in-memory database quirks
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();

        var user = new User 
        { 
            Id = Guid.NewGuid(), 
            IsOnline = true, 
            IsVerified = true, 
            IsDeleted = false 
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserSummaryAsync();

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.TotalUsers);
        Assert.Equal(1, result.Data.OnlineUsers);
        Assert.Equal(1, result.Data.VerifiedUsers);
        Assert.Equal(0, result.Data.DeletedUsers);
    }

    [Fact]
    public async Task GetUserSummaryAsync_OfflineUser_ReturnsCorrectCounts()
    {
        // Arrange - Test with an offline user
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();

        var user = new User 
        { 
            Id = Guid.NewGuid(), 
            IsOnline = false, 
            IsVerified = true, 
            IsDeleted = false 
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserSummaryAsync();

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.TotalUsers);
        Assert.Equal(0, result.Data.OnlineUsers);
        Assert.Equal(1, result.Data.VerifiedUsers);
        Assert.Equal(0, result.Data.DeletedUsers);
    }

    [Fact]
    public async Task GetUserSummaryAsync_UnverifiedUser_ReturnsCorrectCounts()
    {
        // Arrange - Test with an unverified user
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();

        var user = new User 
        { 
            Id = Guid.NewGuid(), 
            IsOnline = false, 
            IsVerified = false, 
            IsDeleted = false 
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userService.GetUserSummaryAsync();

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.TotalUsers);
        Assert.Equal(0, result.Data.OnlineUsers);
        Assert.Equal(0, result.Data.VerifiedUsers);
        Assert.Equal(0, result.Data.DeletedUsers);
    }
}