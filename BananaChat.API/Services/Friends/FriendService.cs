using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Users;

namespace BananaChat.API.Services.Friends;

public class FriendService : IFriendService
{
    private readonly IFriendRepository _friendRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserService _userService;

    public FriendService(
        IFriendRepository friendRepository,
        IUserRepository userRepository,
        IUserService userService)
    {
        _friendRepository = friendRepository;
        _userRepository = userRepository;
        _userService = userService;
    }

    public async Task<ApiResponse<FriendRequestResponseDto>> SendFriendRequestAsync(Guid senderId, SendFriendRequestDto request)
    {
        try
        {
            // Find the receiver by email
            var receiver = await _userRepository.GetByEmailAsync(request.ReceiverEmail);
            if (receiver == null)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "User with this email not found",
                    Errors = new List<string> { "User with this email not found" }
                };
            }

            // Check if sender is trying to add themselves
            if (senderId == receiver.Id)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "Cannot send friend request to yourself",
                    Errors = new List<string> { "Cannot send friend request to yourself" }
                };
            }

            // Check if they are already friends
            var areFriends = await _friendRepository.AreFriendsAsync(senderId, receiver.Id);
            if (areFriends)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "You are already friends with this user",
                    Errors = new List<string> { "You are already friends with this user" }
                };
            }

            // Check if there's already a pending request
            var hasPendingRequest = await _friendRepository.HasPendingRequestAsync(senderId, receiver.Id);
            if (hasPendingRequest)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "Friend request already sent and pending",
                    Errors = new List<string> { "Friend request already sent and pending" }
                };
            }

            // Create the friend request
            var friendRequest = new FriendRequest
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = receiver.Id,
                Status = "Pending",
                SentAt = DateTime.UtcNow
            };

            var createdRequest = await _friendRepository.CreateFriendRequestAsync(friendRequest);

            // Get sender details for response
            var sender = await _userRepository.GetByIdAsync(senderId);

            var response = new FriendRequestResponseDto
            {
                Id = createdRequest.Id,
                SenderUsername = sender?.Username ?? "Unknown",
                SenderEmail = sender?.EmailAddress ?? "Unknown",
                Status = createdRequest.Status,
                SentAt = createdRequest.SentAt
            };

            return new ApiResponse<FriendRequestResponseDto>
            {
                Success = true,
                Message = "Friend request sent successfully",
                Data = response
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<FriendRequestResponseDto>
            {
                Success = false,
                Message = "Error sending friend request",
                Errors = new List<string> { $"Error sending friend request: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<FriendRequestResponseDto>>> GetPendingRequestsAsync(Guid userId)
    {
        try
        {
            var pendingRequests = await _friendRepository.GetPendingRequestsForUserAsync(userId);

            var response = pendingRequests.Select(fr => new FriendRequestResponseDto
            {
                Id = fr.Id,
                SenderUsername = fr.Sender?.Username ?? "Unknown",
                SenderEmail = fr.Sender?.EmailAddress ?? "Unknown",
                Status = fr.Status,
                SentAt = fr.SentAt
            });

            return new ApiResponse<IEnumerable<FriendRequestResponseDto>>
            {
                Success = true,
                Message = "Pending requests retrieved successfully",
                Data = response
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<IEnumerable<FriendRequestResponseDto>>
            {
                Success = false,
                Message = "Error getting pending requests",
                Errors = new List<string> { $"Error getting pending requests: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<FriendListDto>>> GetFriendsListAsync(Guid userId)
    {
        try
        {
            var friends = await _friendRepository.GetFriendsForUserAsync(userId);

            var response = friends.Select(f => new FriendListDto
            {
                Id = f.FriendUser.Id,
                Username = f.FriendUser.Username,
                Email = f.FriendUser.EmailAddress,
                IsOnline = f.FriendUser.IsOnline,
                LastSeen = f.FriendUser.LastSeen ?? f.FriendUser.CreatedAt
            });

            return new ApiResponse<IEnumerable<FriendListDto>>
            {
                Success = true,
                Message = "Friends list retrieved successfully",
                Data = response
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<IEnumerable<FriendListDto>>
            {
                Success = false,
                Message = "Error getting friends list",
                Errors = new List<string> { $"Error getting friends list: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<FriendRequestResponseDto>> UpdateFriendRequestAsync(Guid userId, UpdateFriendRequestDto request)
    {
        try
        {
            // Get the friend request
            var friendRequest = await _friendRepository.GetFriendRequestByIdAsync(request.RequestId);
            if (friendRequest == null)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "Friend request not found",
                    Errors = new List<string> { "Friend request not found" }
                };
            }

            // Verify the user is the receiver of the request
            if (friendRequest.ReceiverId != userId)
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "You can only respond to friend requests sent to you",
                    Errors = new List<string> { "You can only respond to friend requests sent to you" }
                };
            }

            // Check if request is still pending
            if (friendRequest.Status != "Pending")
            {
                return new ApiResponse<FriendRequestResponseDto>
                {
                    Success = false,
                    Message = "Friend request has already been processed",
                    Errors = new List<string> { "Friend request has already been processed" }
                };
            }

            // Update the request status
            friendRequest.Status = request.Status;
            var updatedRequest = await _friendRepository.UpdateFriendRequestAsync(friendRequest);

            // If accepted, create the friendship (two-way)
            if (request.Status == "Accepted")
            {
                // Create friendship A → B
                var friendship1 = new Friend
                {
                    Id = Guid.NewGuid(),
                    UserId = friendRequest.SenderId,
                    FriendId = friendRequest.ReceiverId
                };

                // Create friendship B → A
                var friendship2 = new Friend
                {
                    Id = Guid.NewGuid(),
                    UserId = friendRequest.ReceiverId,
                    FriendId = friendRequest.SenderId
                };

                await _friendRepository.CreateFriendshipAsync(friendship1);
                await _friendRepository.CreateFriendshipAsync(friendship2);
            }

            // Get sender details for response
            var sender = await _userRepository.GetByIdAsync(friendRequest.SenderId);

            var response = new FriendRequestResponseDto
            {
                Id = updatedRequest.Id,
                SenderUsername = sender?.Username ?? "Unknown",
                SenderEmail = sender?.EmailAddress ?? "Unknown",
                Status = updatedRequest.Status,
                SentAt = updatedRequest.SentAt
            };

            return new ApiResponse<FriendRequestResponseDto>
            {
                Success = true,
                Message = $"Friend request {request.Status.ToLower()} successfully",
                Data = response
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<FriendRequestResponseDto>
            {
                Success = false,
                Message = "Error updating friend request",
                Errors = new List<string> { $"Error updating friend request: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<FriendRequestSummaryDto>> GetFriendSummaryAsync(Guid userId)
    {
        try
        {
            var pendingCount = await _friendRepository.GetPendingRequestCountAsync(userId);
            var totalFriends = await _friendRepository.GetFriendCountAsync(userId);
            var onlineFriends = await _friendRepository.GetOnlineFriendCountAsync(userId);

            var summary = new FriendRequestSummaryDto
            {
                PendingRequests = pendingCount,
                TotalFriends = totalFriends,
                OnlineFriends = onlineFriends
            };

            return new ApiResponse<FriendRequestSummaryDto>
            {
                Success = true,
                Message = "Friend summary retrieved successfully",
                Data = summary
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<FriendRequestSummaryDto>
            {
                Success = false,
                Message = "Error getting friend summary",
                Errors = new List<string> { $"Error getting friend summary: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> AreFriendsAsync(Guid userId1, Guid userId2)
    {
        try
        {
            var areFriends = await _friendRepository.AreFriendsAsync(userId1, userId2);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Friendship status checked successfully",
                Data = areFriends
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error checking friendship status",
                Errors = new List<string> { $"Error checking friendship status: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> RemoveFriendAsync(Guid userId, Guid friendId)
    {
        try
        {
            // Verify they are friends
            var areFriends = await _friendRepository.AreFriendsAsync(userId, friendId);
            if (!areFriends)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "You are not friends with this user",
                    Errors = new List<string> { "You are not friends with this user" }
                };
            }

            // Remove the friendship
            await _friendRepository.DeleteFriendshipAsync(userId, friendId);

            // Update the friend request status to "Removed" for audit trail
            var friendRequest = await _friendRepository.GetFriendRequestBetweenUsersAsync(userId, friendId);
            if (friendRequest != null && friendRequest.Status == "Accepted")
            {
                friendRequest.Status = "Removed";
                await _friendRepository.UpdateFriendRequestAsync(friendRequest);
            }

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Friend removed successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error removing friend",
                Errors = new List<string> { $"Error removing friend: {ex.Message}" }
            };
        }
    }
}