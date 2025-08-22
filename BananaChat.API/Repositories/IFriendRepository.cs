using BananaChat.API.Models;
using BananaChat.API.DTOs;

namespace BananaChat.API.Repositories;

public interface IFriendRepository
{
    Task<FriendRequest?> GetFriendRequestByIdAsync(Guid requestId);
    Task<FriendRequest?> GetPendingFriendRequestAsync(Guid senderId, Guid receiverId);
    Task<IEnumerable<FriendRequest>> GetPendingRequestsForUserAsync(Guid userId);
    Task<IEnumerable<Friend>> GetFriendsForUserAsync(Guid userId);
    Task<bool> AreFriendsAsync(Guid userId1, Guid userId2);
    Task<bool> HasPendingRequestAsync(Guid senderId, Guid receiverId);
    Task<FriendRequest> CreateFriendRequestAsync(FriendRequest request);
    Task<FriendRequest> UpdateFriendRequestAsync(FriendRequest request);
    Task<Friend> CreateFriendshipAsync(Friend friendship);
    Task DeleteFriendRequestAsync(Guid requestId);
    Task DeleteFriendshipAsync(Guid userId1, Guid userId2);
    Task<int> GetPendingRequestCountAsync(Guid userId);
    Task<int> GetFriendCountAsync(Guid userId);
    Task<int> GetOnlineFriendCountAsync(Guid userId);
    Task<FriendRequest?> GetFriendRequestBetweenUsersAsync(Guid userId1, Guid userId2);
} 