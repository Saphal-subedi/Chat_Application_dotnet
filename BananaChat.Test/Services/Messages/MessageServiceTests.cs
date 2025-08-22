using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Friends;
using BananaChat.API.Services.Messages;
using BananaChat.API.Services.Encryption;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BananaChat.Test.Services.Messages;

public class MessageServiceTests
{
    private readonly Mock<IMessageRepository> _mockMessageRepository;
    private readonly Mock<IFriendService> _mockFriendService;
    private readonly Mock<IEncryptionService> _mockEncryptionService;
    private readonly Mock<ILogger<MessageService>> _mockLogger;
    private readonly MessageService _messageService;

    public MessageServiceTests()
    {
        _mockMessageRepository = new Mock<IMessageRepository>();
        _mockFriendService = new Mock<IFriendService>();
        _mockEncryptionService = new Mock<IEncryptionService>();
        _mockLogger = new Mock<ILogger<MessageService>>();

        _messageService = new MessageService(
            _mockMessageRepository.Object,
            _mockFriendService.Object,
            _mockEncryptionService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task SendMessageAsync_ValidFriends_ShouldEncryptAndReturnSuccess()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var plainMessage = "Hello, friend!";
        var encryptedMessage = "encrypted_message_content";

        _mockFriendService.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = true });

        _mockEncryptionService.Setup(x => x.Encrypt(plainMessage))
            .Returns(encryptedMessage);

        var createdMessage = new Message
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            ReceiverId = receiverId,
            Body = encryptedMessage, // Should be encrypted
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _mockMessageRepository.Setup(x => x.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync(createdMessage);

        // Act
        var result = await _messageService.SendMessageAsync(senderId, receiverId, plainMessage);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(senderId, result.Data.SenderId);
        Assert.Equal(receiverId, result.Data.ReceiverId);
        Assert.Equal(plainMessage, result.Data.Message); // Should return original message
        Assert.False(result.Data.IsRead);

        _mockEncryptionService.Verify(x => x.Encrypt(plainMessage), Times.Once);
        _mockMessageRepository.Verify(x => x.CreateAsync(It.Is<Message>(m => m.Body == encryptedMessage)), Times.Once);
    }

    [Fact]
    public async Task SendMessageAsync_NotFriends_ShouldReturnFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var message = "Hello, stranger!";

        _mockFriendService.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = false });

        // Act
        var result = await _messageService.SendMessageAsync(senderId, receiverId, message);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You can only send messages to friends", result.Message);
        Assert.Contains("Friendship required to send messages", result.Errors);

        _mockMessageRepository.Verify(x => x.CreateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task GetMessageHistoryAsync_ValidFriends_ShouldDecryptMessages()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var page = 1;
        var pageSize = 10;

        _mockFriendService.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = true });

        var encryptedMessages = new List<Message>
        {
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = userId,
                ReceiverId = friendId,
                Body = "encrypted_hello",
                SentAt = DateTime.UtcNow,
                IsRead = true
            },
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = friendId,
                ReceiverId = userId,
                Body = "encrypted_hi_there",
                SentAt = DateTime.UtcNow.AddMinutes(1),
                IsRead = false
            }
        };

        _mockMessageRepository.Setup(x => x.GetMessagesBetweenUsersAsync(userId, friendId, page, pageSize))
            .ReturnsAsync(encryptedMessages);
        _mockMessageRepository.Setup(x => x.GetMessageCountBetweenUsersAsync(userId, friendId))
            .ReturnsAsync(2);

        _mockEncryptionService.Setup(x => x.Decrypt("encrypted_hello"))
            .Returns("Hello!");
        _mockEncryptionService.Setup(x => x.Decrypt("encrypted_hi_there"))
            .Returns("Hi there!");

        // Act
        var result = await _messageService.GetMessageHistoryAsync(userId, friendId, page, pageSize);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Messages.Count);
        Assert.Equal("Hello!", result.Data.Messages[0].Message);
        Assert.Equal("Hi there!", result.Data.Messages[1].Message);

        _mockEncryptionService.Verify(x => x.Decrypt("encrypted_hello"), Times.Once);
        _mockEncryptionService.Verify(x => x.Decrypt("encrypted_hi_there"), Times.Once);
    }

    [Fact]
    public async Task GetMessageHistoryAsync_NotFriends_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var page = 1;
        var pageSize = 10;

        _mockFriendService.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = false });

        // Act
        var result = await _messageService.GetMessageHistoryAsync(userId, friendId, page, pageSize);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You can only view messages with friends", result.Message);
        Assert.Contains("Friendship required to view messages", result.Errors);

        _mockMessageRepository.Verify(x => x.GetMessagesBetweenUsersAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task MarkMessageAsReadAsync_ValidReceiver_ShouldReturnSuccess()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var message = new Message
        {
            Id = messageId,
            SenderId = Guid.NewGuid(),
            ReceiverId = userId,
            Body = "Test message",
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync(message);
        _mockMessageRepository.Setup(x => x.UpdateAsync(It.IsAny<Message>()))
            .ReturnsAsync(message);

        // Act
        var result = await _messageService.MarkMessageAsReadAsync(messageId, userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);

        _mockMessageRepository.Verify(x => x.UpdateAsync(It.Is<Message>(m => m.IsRead)), Times.Once);
    }

    [Fact]
    public async Task MarkMessageAsReadAsync_NotReceiver_ShouldReturnFailure()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var message = new Message
        {
            Id = messageId,
            SenderId = userId,
            ReceiverId = Guid.NewGuid(), // Different user
            Body = "Test message",
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync(message);

        // Act
        var result = await _messageService.MarkMessageAsReadAsync(messageId, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You can only mark messages sent to you as read", result.Message);
        Assert.Contains("Unauthorized to mark this message as read", result.Errors);

        _mockMessageRepository.Verify(x => x.UpdateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task DeleteMessageAsync_ValidSender_ShouldReturnSuccess()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var message = new Message
        {
            Id = messageId,
            SenderId = userId,
            ReceiverId = Guid.NewGuid(),
            Body = "Test message",
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync(message);

        // Act
        var result = await _messageService.DeleteMessageAsync(messageId, userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);

        _mockMessageRepository.Verify(x => x.DeleteAsync(messageId), Times.Once);
    }

    [Fact]
    public async Task DeleteMessageAsync_NotSender_ShouldReturnFailure()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var message = new Message
        {
            Id = messageId,
            SenderId = Guid.NewGuid(), // Different user
            ReceiverId = userId,
            Body = "Test message",
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync(message);

        // Act
        var result = await _messageService.DeleteMessageAsync(messageId, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("You can only delete messages you sent", result.Message);
        Assert.Contains("Unauthorized to delete this message", result.Errors);

        _mockMessageRepository.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetUnreadMessagesAsync_ValidUser_ShouldDecryptMessages()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var encryptedMessages = new List<Message>
        {
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = Guid.NewGuid(),
                ReceiverId = userId,
                Body = "encrypted_unread_message",
                SentAt = DateTime.UtcNow,
                IsRead = false
            }
        };

        _mockMessageRepository.Setup(x => x.GetUnreadMessagesForUserAsync(userId))
            .ReturnsAsync(encryptedMessages);

        _mockEncryptionService.Setup(x => x.Decrypt("encrypted_unread_message"))
            .Returns("Unread message content");

        // Act
        var result = await _messageService.GetUnreadMessagesAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        Assert.Equal("Unread message content", result.Data[0].Message);

        _mockEncryptionService.Verify(x => x.Decrypt("encrypted_unread_message"), Times.Once);
    }

    [Fact]
    public async Task GetUnreadMessagesAsync_NoUnreadMessages_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockMessageRepository.Setup(x => x.GetUnreadMessagesForUserAsync(userId))
            .ReturnsAsync(new List<Message>());

        // Act
        var result = await _messageService.GetUnreadMessagesAsync(userId);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);

        _mockMessageRepository.Verify(x => x.GetUnreadMessagesForUserAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetUnreadMessagesAsync_RepositoryError_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockMessageRepository.Setup(x => x.GetUnreadMessagesForUserAsync(userId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _messageService.GetUnreadMessagesAsync(userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to retrieve unread messages", result.Message);
        Assert.Contains("Internal server error", result.Errors);

        _mockMessageRepository.Verify(x => x.GetUnreadMessagesForUserAsync(userId), Times.Once);
    }

    [Fact]
    public async Task SendMessageAsync_EmptyMessage_ShouldReturnFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var message = "";

        // Act
        var result = await _messageService.SendMessageAsync(senderId, receiverId, message);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to send message", result.Message);
        _mockMessageRepository.Verify(x => x.CreateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task SendMessageAsync_WhitespaceMessage_ShouldReturnFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var message = "   ";

        // Act
        var result = await _messageService.SendMessageAsync(senderId, receiverId, message);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to send message", result.Message);
        _mockMessageRepository.Verify(x => x.CreateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task SendMessageAsync_SameSenderAndReceiver_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var message = "Sending message to myself";

        // Act
        var result = await _messageService.SendMessageAsync(userId, userId, message);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to send message", result.Message);
        _mockMessageRepository.Verify(x => x.CreateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task MarkMessageAsReadAsync_MessageNotFound_ShouldReturnFailure()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync((Message?)null);

        // Act
        var result = await _messageService.MarkMessageAsReadAsync(messageId, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Message not found", result.Message);
        Assert.Contains("Message does not exist", result.Errors);

        _mockMessageRepository.Verify(x => x.UpdateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task MarkMessageAsReadAsync_MessageAlreadyRead_ShouldReturnSuccess()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var message = new Message
        {
            Id = messageId,
            SenderId = Guid.NewGuid(),
            ReceiverId = userId,
            Body = "Test message",
            SentAt = DateTime.UtcNow,
            IsRead = true // Already read
        };

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync(message);
        _mockMessageRepository.Setup(x => x.UpdateAsync(It.IsAny<Message>()))
            .ReturnsAsync(message);

        // Act
        var result = await _messageService.MarkMessageAsReadAsync(messageId, userId);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        // The implementation calls UpdateAsync even if already read
        _mockMessageRepository.Verify(x => x.UpdateAsync(It.IsAny<Message>()), Times.Once);
    }

    [Fact]
    public async Task DeleteMessageAsync_MessageNotFound_ShouldReturnFailure()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _mockMessageRepository.Setup(x => x.GetByIdAsync(messageId))
            .ReturnsAsync((Message?)null);

        // Act
        var result = await _messageService.DeleteMessageAsync(messageId, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Message not found", result.Message);
        Assert.Contains("Message does not exist", result.Errors);

        _mockMessageRepository.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetMessageHistoryAsync_InvalidPage_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var page = 0; // Invalid page
        var pageSize = 10;

        // Act
        var result = await _messageService.GetMessageHistoryAsync(userId, friendId, page, pageSize);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to retrieve message history", result.Message);
        _mockMessageRepository.Verify(x => x.GetMessagesBetweenUsersAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetMessageHistoryAsync_InvalidPageSize_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var page = 1;
        var pageSize = 0; // Invalid page size

        // Act
        var result = await _messageService.GetMessageHistoryAsync(userId, friendId, page, pageSize);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to retrieve message history", result.Message);
        _mockMessageRepository.Verify(x => x.GetMessagesBetweenUsersAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task SendMessageAsync_EncryptionFails_ShouldReturnFailure()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var message = "Hello, friend!";

        _mockFriendService.Setup(x => x.AreFriendsAsync(senderId, receiverId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = true });

        _mockEncryptionService.Setup(x => x.Encrypt(message))
            .Throws(new Exception("Encryption failed"));

        // Act
        var result = await _messageService.SendMessageAsync(senderId, receiverId, message);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to send message", result.Message);
        Assert.Contains("Internal server error", result.Errors);

        _mockMessageRepository.Verify(x => x.CreateAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task GetMessageHistoryAsync_DecryptionFails_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var friendId = Guid.NewGuid();
        var page = 1;
        var pageSize = 10;

        _mockFriendService.Setup(x => x.AreFriendsAsync(userId, friendId))
            .ReturnsAsync(new ApiResponse<bool> { Success = true, Data = true });

        var encryptedMessages = new List<Message>
        {
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = userId,
                ReceiverId = friendId,
                Body = "encrypted_message",
                SentAt = DateTime.UtcNow,
                IsRead = true
            }
        };

        _mockMessageRepository.Setup(x => x.GetMessagesBetweenUsersAsync(userId, friendId, page, pageSize))
            .ReturnsAsync(encryptedMessages);
        _mockMessageRepository.Setup(x => x.GetMessageCountBetweenUsersAsync(userId, friendId))
            .ReturnsAsync(1);

        _mockEncryptionService.Setup(x => x.Decrypt("encrypted_message"))
            .Throws(new Exception("Decryption failed"));

        // Act
        var result = await _messageService.GetMessageHistoryAsync(userId, friendId, page, pageSize);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Failed to retrieve message history", result.Message);
        Assert.Contains("Internal server error", result.Errors);
    }
} 