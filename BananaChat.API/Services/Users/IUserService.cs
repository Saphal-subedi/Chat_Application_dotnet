using BananaChat.API.DTOs;

namespace BananaChat.API.Services.Users;

public interface IUserService
{
    Task<ApiResponse<UserProfileDto>> GetUserProfileAsync(Guid userId);
    Task<ApiResponse<UserProfileDto>> UpdateUserProfileAsync(Guid userId, UpdateUserProfileDto request);
    Task<ApiResponse<IEnumerable<UserListDto>>> GetUsersListAsync(UserSearchDto search);
    Task<ApiResponse<UserSummaryDto>> GetUserSummaryAsync();
    Task<ApiResponse<bool>> DeleteUserAsync(Guid userId);
    Task<ApiResponse<bool>> DeactivateUserAsync(Guid userId);
    Task<ApiResponse<bool>> ReactivateUserAsync(Guid userId);
    Task<ApiResponse<bool>> SetUserOnlineStatusAsync(Guid userId, bool isOnline);
}
