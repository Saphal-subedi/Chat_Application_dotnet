using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Friends;
using BananaChat.API.Services.Encryption;

namespace BananaChat.API.Services.Messages;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IFriendService _friendService;
    private readonly IEncryptionService _encryptionService;
    private readonly ILogger<MessageService> _logger;

    public MessageService(
        IMessageRepository messageRepository,
        IFriendService friendService,
        IEncryptionService encryptionService,
        ILogger<MessageService> logger)
    {
        _messageRepository = messageRepository;
        _friendService = friendService;
        _encryptionService = encryptionService;
        _logger = logger;
    }

    public async Task<ApiResponse<ChatMessageDto>> SendMessageAsync(Guid senderId, Guid receiverId, string message)
    {
        try
        {
            // Check if users are friends
            var areFriendsResult = await _friendService.AreFriendsAsync(senderId, receiverId);
            if (!areFriendsResult.Success || !areFriendsResult.Data)
            {
                return new ApiResponse<ChatMessageDto>
                {
                    Success = false,
                    Message = "You can only send messages to friends",
                    Errors = new List<string> { "Friendship required to send messages" }
                };
            }

            // Encrypt the message content
            var encryptedMessage = _encryptionService.Encrypt(message) ?? "";

            // Create message entity
            var messageEntity = new Message
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = receiverId,
                Body = encryptedMessage, // Store encrypted message
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            // Save message to database
            await _messageRepository.CreateAsync(messageEntity);

            // Convert to DTO with decrypted message for response
            var messageDto = new ChatMessageDto
            {
                Id = messageEntity.Id,
                SenderId = messageEntity.SenderId,
                ReceiverId = messageEntity.ReceiverId,
                Message = message, // Return original message (not encrypted)
                SentAt = messageEntity.SentAt,
                IsRead = messageEntity.IsRead
            };

            _logger.LogInformation("Encrypted message sent from {SenderId} to {ReceiverId}", senderId, receiverId);

            return new ApiResponse<ChatMessageDto>
            {
                Success = true,
                Message = "Message sent successfully",
                Data = messageDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message from {SenderId} to {ReceiverId}", senderId, receiverId);
            return new ApiResponse<ChatMessageDto>
            {
                Success = false,
                Message = "Failed to send message",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<MessageHistoryResponse>> GetMessageHistoryAsync(Guid userId, Guid friendId, int page, int pageSize)
    {
        try
        {
            // Check if users are friends
            var areFriendsResult = await _friendService.AreFriendsAsync(userId, friendId);
            if (!areFriendsResult.Success || !areFriendsResult.Data)
            {
                return new ApiResponse<MessageHistoryResponse>
                {
                    Success = false,
                    Message = "You can only view messages with friends",
                    Errors = new List<string> { "Friendship required to view messages" }
                };
            }

            // Get messages between users
            var messages = await _messageRepository.GetMessagesBetweenUsersAsync(userId, friendId, page, pageSize);
            var totalCount = await _messageRepository.GetMessageCountBetweenUsersAsync(userId, friendId);

            // Convert to DTOs with decrypted messages
            var messageDtos = messages.Select(m => new ChatMessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Message = _encryptionService.Decrypt(m.Body) ?? "", // Decrypt message
                IsRead = m.IsRead,
                SentAt = m.SentAt
            }).ToList();

            var response = new MessageHistoryResponse
            {
                Messages = messageDtos,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                HasMore = (page * pageSize) < totalCount
            };

            return new ApiResponse<MessageHistoryResponse>
            {
                Success = true,
                Message = "Message history retrieved successfully",
                Data = response
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting message history for user {UserId} with friend {FriendId}", userId, friendId);
            return new ApiResponse<MessageHistoryResponse>
            {
                Success = false,
                Message = "Failed to retrieve message history",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<bool>> MarkMessageAsReadAsync(Guid messageId, Guid userId)
    {
        try
        {
            // Get message
            var message = await _messageRepository.GetByIdAsync(messageId);
            if (message == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Message not found",
                    Errors = new List<string> { "Message does not exist" }
                };
            }

            // Check if user is the receiver
            if (message.ReceiverId != userId)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "You can only mark messages sent to you as read",
                    Errors = new List<string> { "Unauthorized to mark this message as read" }
                };
            }

            // Mark as read
            message.IsRead = true;
            await _messageRepository.UpdateAsync(message);

            _logger.LogInformation("Message {MessageId} marked as read by {UserId}", messageId, userId);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Message marked as read",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking message {MessageId} as read by {UserId}", messageId, userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Failed to mark message as read",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<List<ChatMessageDto>>> GetUnreadMessagesAsync(Guid userId)
    {
        try
        {
            var unreadMessages = await _messageRepository.GetUnreadMessagesForUserAsync(userId);

            var messageDtos = unreadMessages.Select(m => new ChatMessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Message = _encryptionService.Decrypt(m.Body) ?? "", // Decrypt message
                SentAt = m.SentAt,
                IsRead = m.IsRead
            }).ToList();

            return new ApiResponse<List<ChatMessageDto>>
            {
                Success = true,
                Message = "Unread messages retrieved successfully",
                Data = messageDtos
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting unread messages for user {UserId}", userId);
            return new ApiResponse<List<ChatMessageDto>>
            {
                Success = false,
                Message = "Failed to retrieve unread messages",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<bool>> DeleteMessageAsync(Guid messageId, Guid userId)
    {
        try
        {
            // Get message
            var message = await _messageRepository.GetByIdAsync(messageId);
            if (message == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Message not found",
                    Errors = new List<string> { "Message does not exist" }
                };
            }

            // Check if user is the sender
            if (message.SenderId != userId)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "You can only delete messages you sent",
                    Errors = new List<string> { "Unauthorized to delete this message" }
                };
            }

            // Delete message
            await _messageRepository.DeleteAsync(messageId);

            _logger.LogInformation("Message {MessageId} deleted by {UserId}", messageId, userId);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Message deleted successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting message {MessageId} by {UserId}", messageId, userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Failed to delete message",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }
} 