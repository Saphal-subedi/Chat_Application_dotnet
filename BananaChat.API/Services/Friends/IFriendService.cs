using BananaChat.API.DTOs;

namespace BananaChat.API.Services.Friends;

public interface IFriendService
{
    Task<ApiResponse<FriendRequestResponseDto>> SendFriendRequestAsync(Guid senderId, SendFriendRequestDto request);
    Task<ApiResponse<IEnumerable<FriendRequestResponseDto>>> GetPendingRequestsAsync(Guid userId);
    Task<ApiResponse<IEnumerable<FriendListDto>>> GetFriendsListAsync(Guid userId);
    Task<ApiResponse<FriendRequestResponseDto>> UpdateFriendRequestAsync(Guid userId, UpdateFriendRequestDto request);
    Task<ApiResponse<FriendRequestSummaryDto>> GetFriendSummaryAsync(Guid userId);
    Task<ApiResponse<bool>> AreFriendsAsync(Guid userId1, Guid userId2);
    Task<ApiResponse<bool>> RemoveFriendAsync(Guid userId, Guid friendId);
} 