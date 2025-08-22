using BananaChat.API.DTOs;

namespace BananaChat.API.Services.Messages;

public interface IMessageService
{
    Task<ApiResponse<ChatMessageDto>> SendMessageAsync(Guid senderId, Guid receiverId, string message);
    Task<ApiResponse<MessageHistoryResponse>> GetMessageHistoryAsync(Guid userId, Guid friendId, int page, int pageSize);
    Task<ApiResponse<bool>> MarkMessageAsReadAsync(Guid messageId, Guid userId);
    Task<ApiResponse<List<ChatMessageDto>>> GetUnreadMessagesAsync(Guid userId);
    Task<ApiResponse<bool>> DeleteMessageAsync(Guid messageId, Guid userId);
} 