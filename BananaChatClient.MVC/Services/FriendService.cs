using BananaChatClient.MVC.Models;

namespace BananaChatClient.MVC.Services;

public class FriendService : IFriendService
{
    private readonly IApiService _apiService;
    private readonly IAuthService _authService;
    private readonly ILogger<FriendService> _logger;

    public FriendService(
        IApiService apiService,
        IAuthService authService,
        ILogger<FriendService> logger)
    {
        _apiService = apiService;
        _authService = authService;
        _logger = logger;
    }

    public async Task<ApiResponse<List<FriendViewModel>>?> GetFriendsAsync()
    {
        var token = await _authService.GetTokenAsync();
        return await _apiService.GetAsync<ApiResponse<List<FriendViewModel>>>("/api/friends", token);
    }

    public async Task<ApiResponse<List<FriendRequestViewModel>>?> GetFriendRequestsAsync()
    {
        var token = await _authService.GetTokenAsync();
        return await _apiService.GetAsync<ApiResponse<List<FriendRequestViewModel>>>("/api/friends/requests", token);
    }

    public async Task<ApiResponse<bool>?> SendFriendRequestAsync(SendFriendRequestViewModel model)
    {
        var token = await _authService.GetTokenAsync();
        var request = new
        {
            model.ReceiverEmail
        };

        return await _apiService.PostAsync<ApiResponse<bool>>("/api/friends/request", request, token);
    }

    public async Task<ApiResponse<bool>?> UpdateFriendRequestAsync(UpdateFriendRequestViewModel model)
    {
        var token = await _authService.GetTokenAsync();
        var request = new
        {
            model.RequestId,
            model.Status
        };

        return await _apiService.PutAsync<ApiResponse<bool>>($"/api/friends/request/{model.RequestId}", request, token);
    }

    public async Task<ApiResponse<FriendRequestSummaryViewModel>?> GetFriendRequestSummaryAsync()
    {
        var token = await _authService.GetTokenAsync();
        return await _apiService.GetAsync<ApiResponse<FriendRequestSummaryViewModel>>("/api/friends/summary", token);
    }
} 