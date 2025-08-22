using BananaChatClient.MVC.Models;

namespace BananaChatClient.MVC.Services;

public class ChatService : IChatService
{
    private readonly IApiService _apiService;
    private readonly IAuthService _authService;
    private readonly ILogger<ChatService> _logger;

    public ChatService(
        IApiService apiService,
        IAuthService authService,
        ILogger<ChatService> logger)
    {
        _apiService = apiService;
        _authService = authService;
        _logger = logger;
    }

    public async Task<ApiResponse<MessageHistoryViewModel>?> GetMessageHistoryAsync(Guid friendId, int page = 1, int pageSize = 50)
    {
        var token = await _authService.GetTokenAsync();
        var currentUserId = await _authService.GetCurrentUserIdAsync();
        
        var response = await _apiService.GetAsync<ApiResponse<MessageHistoryViewModel>>($"/api/messages/{friendId}?page={page}&pageSize={pageSize}", token);
        
        if (response?.Success == true && response.Data != null && currentUserId.HasValue)
        {
            // Mark messages as from current user or not
            foreach (var message in response.Data.Messages)
            {
                message.IsFromCurrentUser = message.SenderId == currentUserId.Value;
            }
        }
        
        return response;
    }

    public async Task<ApiResponse<ChatMessageViewModel>?> SendMessageAsync(SendMessageViewModel model)
    {
        var token = await _authService.GetTokenAsync();
        var currentUserId = await _authService.GetCurrentUserIdAsync();
        
        var request = new
        {
            model.ReceiverId,
            model.Message
        };

        var response = await _apiService.PostAsync<ApiResponse<ChatMessageViewModel>>("/api/messages", request, token);
        
        if (response?.Success == true && response.Data != null && currentUserId.HasValue)
        {
            response.Data.IsFromCurrentUser = response.Data.SenderId == currentUserId.Value;
        }
        
        return response;
    }

    public async Task<ApiResponse<bool>?> MarkMessageAsReadAsync(Guid messageId)
    {
        var token = await _authService.GetTokenAsync();
        return await _apiService.PutAsync<ApiResponse<bool>>($"/api/messages/{messageId}/read", new { }, token);
    }
} 