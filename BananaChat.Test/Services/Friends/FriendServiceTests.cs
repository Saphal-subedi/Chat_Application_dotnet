using Moq;
using Xunit;
using BananaChat.API.Services.Friends;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Users;
using BananaChat.API.DTOs;
using BananaChat.API.Models;

namespace BananaChat.Test.Services.Friends;

public class FriendServiceTests
{
    private readonly Mock<IFriendRepository> _mockFriendRepository;
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IUserService> _mockUserService;
    private readonly FriendService _friendService;

    public FriendServiceTests()
    {
        _mockFriendRepository = new Mock<IFriendRepository>();
        _mockUserRepository = new Mock<IUserRepository>();
        _mockUserService = new Mock<IUserService>();
        _friendService = new FriendService(_mockFriendRepository.Object, _mockUserRepository.Object, _mockUserService.Object);
    }

    [Fact]
    public async Task SendFriendRequestAsync_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var request = new SendFriendRequestDto { ReceiverEmail = "receiver@test.com" };
        
        var sender = new User { Id = senderId, Username = "sender", EmailAddress = "sender@test.com" };
        var receiver = new User { Id = receiverId, Username = "receiver", EmailAddress = "receiver@test.com" };
        
        var friendRequest = new FriendRequest
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            ReceiverId = receiverId,
            Status = "Pending",
            SentAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.ReceiverEmail))
            .ReturnsAsync(receiver);
        _mockFriendRepository.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(false);
        _mockFriendRepository.Setup(x => x.HasPendingRequestAsync(senderId, receiverId))
            .ReturnsAsync(false);
        _mockFriendRepository.Setup(x => x.CreateFriendRequestAsync(It.IsAny<FriendRequest>()))
            .ReturnsAsync(friendRequest);
        _mockUserRepository.Setup(x => x.GetByIdAsync(senderId))
            .ReturnsAsync(sender);

        // Act
        var result = await _friendService.SendFriendRequestAsync(senderId, request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(friendRequest.Id, result.Data.Id);
        Assert.Equal("sender", result.Data.SenderUsername);
        Assert.Equal("sender@test.com", result.Data.SenderEmail);
        Assert.Equal("Pending", result.Data.Status);
    }

    [Fact]
    public async Task SendFriendRequestAsync_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var request = new SendFriendRequestDto { ReceiverEmail = "nonexistent@test.com" };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.ReceiverEmail))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _friendService.SendFriendRequestAsync(senderId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("User with this email not found", result.Message);
    }

    [Fact]
    public async Task SendFriendRequestAsync_SelfRequest_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new SendFriendRequestDto { ReceiverEmail = "user@test.com" };
        var user = new User { Id = userId, EmailAddress = "user@test.com" };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.ReceiverEmail))
            .ReturnsAsync(user);

        // Act
        var result = await _friendService.SendFriendRequestAsync(userId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Cannot send friend request to yourself", result.Message);
    }

    [Fact]
    public async Task SendFriendRequestAsync_AlreadyFriends_ReturnsFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var request = new SendFriendRequestDto { ReceiverEmail = "receiver@test.com" };
        var receiver = new User { Id = receiverId, EmailAddress = "receiver@test.com" };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.ReceiverEmail))
            .ReturnsAsync(receiver);
        _mockFriendRepository.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(true);

        // Act
        var result = await _friendService.SendFriendRequestAsync(senderId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You are already friends with this user", result.Message);
    }

    [Fact]
    public async Task SendFriendRequestAsync_PendingRequestExists_ReturnsFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var request = new SendFriendRequestDto { ReceiverEmail = "receiver@test.com" };
        var receiver = new User { Id = receiverId, EmailAddress = "receiver@test.com" };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(request.ReceiverEmail))
            .ReturnsAsync(receiver);
        _mockFriendRepository.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(false);
        _mockFriendRepository.Setup(x => x.HasPendingRequestAsync(senderId, receiverId))
            .ReturnsAsync(true);

        // Act
        var result = await _friendService.SendFriendRequestAsync(senderId, request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Friend request already sent and pending", result.Message);
    }

    [Fact]
    public async Task GetPendingRequestsAsync_ValidUserId_ReturnsRequests()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var pendingRequests = new List<FriendRequest>
        {
            new FriendRequest
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = userId,
                Status = "Pending",
                SentAt = DateTime.UtcNow,
                Sender = new User { Id = senderId, Username = "sender", EmailAddress = "sender@test.com" }
            }
        };

        _mockFriendRepository.Setup(x => x.GetPendingRequestsForUserAsync(userId))
            .ReturnsAsync(pendingRequests);

        // Act
        var result = await _friendService.GetPendingRequestsAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        var request = result.Data.First();
        Assert.Equal("sender", request.SenderUsername);
        Assert.Equal("sender@test.com", request.SenderEmail);
        Assert.Equal("Pending", request.Status);
    }

    [Fact]
    public async Task GetFriendsListAsync_ValidUserId_ReturnsFriends()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var friends = new List<Friend>
        {
            new Friend
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FriendId = friendId,
                FriendUser = new User { Id = friendId, Username = "friend", EmailAddress = "friend@test.com", IsOnline = true }
            }
        };

        _mockFriendRepository.Setup(x => x.GetFriendsForUserAsync(userId))
            .ReturnsAsync(friends);

        // Act
        var result = await _friendService.GetFriendsListAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        var friend = result.Data.First();
        Assert.Equal(friendId, friend.Id);
        Assert.Equal("friend", friend.Username);
        Assert.Equal("friend@test.com", friend.Email);
        Assert.True(friend.IsOnline);
    }

    [Fact]
    public async Task UpdateFriendRequestAsync_AcceptRequest_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var requestId = Guid.NewGuid();
        var updateRequest = new UpdateFriendRequestDto { RequestId = requestId, Status = "Accepted" };
        
        var friendRequest = new FriendRequest
        {
            Id = requestId,
            SenderId = senderId,
            ReceiverId = userId,
            Status = "Pending",
            SentAt = DateTime.UtcNow
        };

        var sender = new User { Id = senderId, Username = "sender", EmailAddress = "sender@test.com" };

        _mockFriendRepository.Setup(x => x.GetFriendRequestByIdAsync(requestId))
            .ReturnsAsync(friendRequest);
        _mockFriendRepository.Setup(x => x.UpdateFriendRequestAsync(It.IsAny<FriendRequest>()))
            .ReturnsAsync(friendRequest);
        _mockFriendRepository.Setup(x => x.CreateFriendshipAsync(It.IsAny<Friend>()))
            .ReturnsAsync(new Friend());
        _mockUserRepository.Setup(x => x.GetByIdAsync(senderId))
            .ReturnsAsync(sender);

        // Act
        var result = await _friendService.UpdateFriendRequestAsync(userId, updateRequest);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Accepted", result.Data.Status);
        _mockFriendRepository.Verify(x => x.CreateFriendshipAsync(It.IsAny<Friend>()), Times.Exactly(2));
    }

    [Fact]
    public async Task UpdateFriendRequestAsync_RequestNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var requestId = Guid.NewGuid();
        var updateRequest = new UpdateFriendRequestDto { RequestId = requestId, Status = "Accepted" };

        _mockFriendRepository.Setup(x => x.GetFriendRequestByIdAsync(requestId))
            .ReturnsAsync((FriendRequest?)null);

        // Act
        var result = await _friendService.UpdateFriendRequestAsync(userId, updateRequest);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Friend request not found", result.Message);
    }

    [Fact]
    public async Task UpdateFriendRequestAsync_NotReceiver_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var requestId = Guid.NewGuid();
        var updateRequest = new UpdateFriendRequestDto { RequestId = requestId, Status = "Accepted" };
        
        var friendRequest = new FriendRequest
        {
            Id = requestId,
            SenderId = senderId,
            ReceiverId = Guid.NewGuid(), // Different user
            Status = "Pending",
            SentAt = DateTime.UtcNow
        };

        _mockFriendRepository.Setup(x => x.GetFriendRequestByIdAsync(requestId))
            .ReturnsAsync(friendRequest);

        // Act
        var result = await _friendService.UpdateFriendRequestAsync(userId, updateRequest);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You can only respond to friend requests sent to you", result.Message);
    }

    [Fact]
    public async Task GetFriendSummaryAsync_ValidUserId_ReturnsSummary()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        _mockFriendRepository.Setup(x => x.GetPendingRequestCountAsync(userId))
            .ReturnsAsync(3);
        _mockFriendRepository.Setup(x => x.GetFriendCountAsync(userId))
            .ReturnsAsync(5);
        _mockFriendRepository.Setup(x => x.GetOnlineFriendCountAsync(userId))
            .ReturnsAsync(2);

        // Act
        var result = await _friendService.GetFriendSummaryAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data.PendingRequests);
        Assert.Equal(5, result.Data.TotalFriends);
        Assert.Equal(2, result.Data.OnlineFriends);
    }

    [Fact]
    public async Task AreFriendsAsync_UsersAreFriends_ReturnsTrue()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId1, userId2))
            .ReturnsAsync(true);

        // Act
        var result = await _friendService.AreFriendsAsync(userId1, userId2);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task AreFriendsAsync_UsersNotFriends_ReturnsFalse()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId1, userId2))
            .ReturnsAsync(false);

        // Act
        var result = await _friendService.AreFriendsAsync(userId1, userId2);

        // Assert
        Assert.True(result.Success);
        Assert.False(result.Data);
    }

    [Fact]
    public async Task RemoveFriendAsync_ValidFriendship_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var friendRequest = new FriendRequest
        {
            Id = Guid.NewGuid(),
            SenderId = userId,
            ReceiverId = friendId,
            Status = "Accepted",
            SentAt = DateTime.UtcNow
        };

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(true);
        _mockFriendRepository.Setup(x => x.DeleteFriendshipAsync(userId, friendId))
            .Returns(Task.CompletedTask);
        _mockFriendRepository.Setup(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId))
            .ReturnsAsync(friendRequest);
        _mockFriendRepository.Setup(x => x.UpdateFriendRequestAsync(It.IsAny<FriendRequest>()))
            .ReturnsAsync(friendRequest);

        // Act
        var result = await _friendService.RemoveFriendAsync(userId, friendId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockFriendRepository.Verify(x => x.DeleteFriendshipAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.UpdateFriendRequestAsync(It.Is<FriendRequest>(fr => fr.Status == "Removed")), Times.Once);
    }

    [Fact]
    public async Task RemoveFriendAsync_NotFriends_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(false);

        // Act
        var result = await _friendService.RemoveFriendAsync(userId, friendId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You are not friends with this user", result.Message);
        _mockFriendRepository.Verify(x => x.DeleteFriendshipAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveFriendAsync_ValidFriendship_NoFriendRequest_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(true);
        _mockFriendRepository.Setup(x => x.DeleteFriendshipAsync(userId, friendId))
            .Returns(Task.CompletedTask);
        _mockFriendRepository.Setup(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId))
            .ReturnsAsync((FriendRequest?)null);

        // Act
        var result = await _friendService.RemoveFriendAsync(userId, friendId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockFriendRepository.Verify(x => x.DeleteFriendshipAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.UpdateFriendRequestAsync(It.IsAny<FriendRequest>()), Times.Never);
    }

    [Fact]
    public async Task RemoveFriendAsync_ValidFriendship_RejectedFriendRequest_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var friendRequest = new FriendRequest
        {
            Id = Guid.NewGuid(),
            SenderId = userId,
            ReceiverId = friendId,
            Status = "Rejected", // Not "Accepted", so should not be updated
            SentAt = DateTime.UtcNow
        };

        _mockFriendRepository.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(true);
        _mockFriendRepository.Setup(x => x.DeleteFriendshipAsync(userId, friendId))
            .Returns(Task.CompletedTask);
        _mockFriendRepository.Setup(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId))
            .ReturnsAsync(friendRequest);

        // Act
        var result = await _friendService.RemoveFriendAsync(userId, friendId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _mockFriendRepository.Verify(x => x.DeleteFriendshipAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.GetFriendRequestBetweenUsersAsync(userId, friendId), Times.Once);
        _mockFriendRepository.Verify(x => x.UpdateFriendRequestAsync(It.IsAny<FriendRequest>()), Times.Never);
    }
} 