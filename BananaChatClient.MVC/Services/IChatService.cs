using BananaChatClient.MVC.Models;

namespace BananaChatClient.MVC.Services;

public interface IChatService
{
    Task<ApiResponse<MessageHistoryViewModel>?> GetMessageHistoryAsync(Guid friendId, int page = 1, int pageSize = 50);
    Task<ApiResponse<ChatMessageViewModel>?> SendMessageAsync(SendMessageViewModel model);
    Task<ApiResponse<bool>?> MarkMessageAsReadAsync(Guid messageId);
} 