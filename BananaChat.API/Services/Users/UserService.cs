using Microsoft.EntityFrameworkCore;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.DTOs;

namespace BananaChat.API.Services.Users;

public class UserService : IUserService
{
    private readonly BananaChatDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(BananaChatDbContext context, IUserRepository userRepository, ILogger<UserService> logger)
    {
        _context = context;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<UserProfileDto>> GetUserProfileAsync(Guid userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new ApiResponse<UserProfileDto>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            var profile = new UserProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                EmailAddress = user.EmailAddress,
                IsVerified = user.IsVerified,
                IsOnline = user.IsOnline,
                LastSeen = user.LastSeen,
                CreatedAt = user.CreatedAt,
                DeletedAt = user.DeletedAt
            };

            return new ApiResponse<UserProfileDto>
            {
                Success = true,
                Message = "User profile retrieved successfully",
                Data = profile
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user profile: {UserId}", userId);
            return new ApiResponse<UserProfileDto>
            {
                Success = false,
                Message = "Error retrieving user profile",
                Errors = new List<string> { $"Error retrieving user profile: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<UserProfileDto>> UpdateUserProfileAsync(Guid userId, UpdateUserProfileDto request)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new ApiResponse<UserProfileDto>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            // Check if username is already taken by another user
            if (await _userRepository.UsernameExistsAsync(request.Username) && user.Username != request.Username)
            {
                return new ApiResponse<UserProfileDto>
                {
                    Success = false,
                    Message = "Username is already taken",
                    Errors = new List<string> { "Username is already taken" }
                };
            }

            // Update username
            user.Username = request.Username;
            await _userRepository.UpdateAsync(user);

            var profile = new UserProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                EmailAddress = user.EmailAddress,
                IsVerified = user.IsVerified,
                IsOnline = user.IsOnline,
                LastSeen = user.LastSeen,
                CreatedAt = user.CreatedAt,
                DeletedAt = user.DeletedAt
            };

            return new ApiResponse<UserProfileDto>
            {
                Success = true,
                Message = "User profile updated successfully",
                Data = profile
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user profile: {UserId}", userId);
            return new ApiResponse<UserProfileDto>
            {
                Success = false,
                Message = "Error updating user profile",
                Errors = new List<string> { $"Error updating user profile: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<UserListDto>>> GetUsersListAsync(UserSearchDto search)
    {
        try
        {
            var query = _context.Users.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search.SearchTerm))
            {
                query = query.Where(u => 
                    u.Username.Contains(search.SearchTerm) || 
                    u.EmailAddress.Contains(search.SearchTerm));
            }

            // Apply pagination
            var users = await query
                .Skip((search.PageNumber - 1) * search.PageSize)
                .Take(search.PageSize)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    EmailAddress = u.EmailAddress,
                    IsOnline = u.IsOnline,
                    LastSeen = u.LastSeen,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<UserListDto>>
            {
                Success = true,
                Message = "Users list retrieved successfully",
                Data = users
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users list");
            return new ApiResponse<IEnumerable<UserListDto>>
            {
                Success = false,
                Message = "Error retrieving users list",
                Errors = new List<string> { $"Error retrieving users list: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<UserSummaryDto>> GetUserSummaryAsync()
    {
        try
        {
            var totalUsers = await _context.Users.CountAsync();
            var onlineUsers = await _context.Users.CountAsync(u => u.IsOnline);
            var verifiedUsers = await _context.Users.CountAsync(u => u.IsVerified);
            var deletedUsers = await _context.Users.CountAsync(u => u.IsDeleted);

            var summary = new UserSummaryDto
            {
                TotalUsers = totalUsers,
                OnlineUsers = onlineUsers,
                VerifiedUsers = verifiedUsers,
                DeletedUsers = deletedUsers
            };

            return new ApiResponse<UserSummaryDto>
            {
                Success = true,
                Message = "User summary retrieved successfully",
                Data = summary
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user summary");
            return new ApiResponse<UserSummaryDto>
            {
                Success = false,
                Message = "Error retrieving user summary",
                Errors = new List<string> { $"Error retrieving user summary: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> DeleteUserAsync(Guid userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Attempted to delete non-existent user: {UserId}", userId);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            // Clean up friend requests manually
            var userFriendRequests = await _context.FriendRequests
                .Where(fr => fr.SenderId == userId || fr.ReceiverId == userId)
                .ToListAsync();

            if (userFriendRequests.Any())
            {
                _context.FriendRequests.RemoveRange(userFriendRequests);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Cleaned up {Count} friend requests for user {UserId}",
                    userFriendRequests.Count, userId);
            }

            // Clean up friend relationships manually
            var userFriends = await _context.Friends
                .Where(f => f.UserId == userId || f.FriendId == userId)
                .ToListAsync();

            if (userFriends.Any())
            {
                _context.Friends.RemoveRange(userFriends);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Cleaned up {Count} friend relationships for user {UserId}",
                    userFriends.Count, userId);
            }

            // Soft delete the user
            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.IsOnline = false; // Ensure user is marked as offline

            await _userRepository.UpdateAsync(user);

            await transaction.CommitAsync();

            _logger.LogInformation("User soft deleted successfully: {UserId}, {EmailAddress}",
                userId, user.EmailAddress);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "User deleted successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error deleting user: {UserId}", userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error deleting user",
                Errors = new List<string> { $"Error deleting user: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> DeactivateUserAsync(Guid userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Attempted to deactivate non-existent user: {UserId}", userId);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            // Mark user as offline and inactive
            user.IsOnline = false;
            user.IsVerified = false; // Require re-verification

            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User deactivated successfully: {UserId}, {EmailAddress}",
                userId, user.EmailAddress);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "User deactivated successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user: {UserId}", userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error deactivating user",
                Errors = new List<string> { $"Error deactivating user: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> ReactivateUserAsync(Guid userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Attempted to reactivate non-existent user: {UserId}", userId);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            // Reactivate the user
            user.IsDeleted = false;
            user.DeletedAt = null;
            user.IsVerified = true; // Assume verified if reactivating

            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User reactivated successfully: {UserId}, {EmailAddress}",
                userId, user.EmailAddress);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "User reactivated successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating user: {UserId}", userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error reactivating user",
                Errors = new List<string> { $"Error reactivating user: {ex.Message}" }
            };
        }
    }

    public async Task<ApiResponse<bool>> SetUserOnlineStatusAsync(Guid userId, bool isOnline)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "User not found",
                    Errors = new List<string> { "User not found" }
                };
            }

            user.IsOnline = isOnline;
            user.LastSeen = isOnline ? null : DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = $"User {(isOnline ? "set online" : "set offline")} successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting user online status: {UserId}", userId);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "Error setting user online status",
                Errors = new List<string> { $"Error setting user online status: {ex.Message}" }
            };
        }
    }
}