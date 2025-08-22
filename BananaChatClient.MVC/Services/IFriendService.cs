using BananaChatClient.MVC.Models;

namespace BananaChatClient.MVC.Services;

public interface IFriendService
{
    Task<ApiResponse<List<FriendViewModel>>?> GetFriendsAsync();
    Task<ApiResponse<List<FriendRequestViewModel>>?> GetFriendRequestsAsync();
    Task<ApiResponse<bool>?> SendFriendRequestAsync(SendFriendRequestViewModel model);
    Task<ApiResponse<bool>?> UpdateFriendRequestAsync(UpdateFriendRequestViewModel model);
    Task<ApiResponse<FriendRequestSummaryViewModel>?> GetFriendRequestSummaryAsync();
} 