using BananaChat.API.DTOs;
using BananaChat.API.Services.Friends;
using BananaChat.API.Services.Users;
using BananaChat.API.Services.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BananaChat.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IFriendService _friendService;
    private readonly IUserService _userService;
    private readonly IMessageService _messageService;
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(
        IFriendService friendService,
        IUserService userService,
        IMessageService messageService,
        ILogger<ChatHub> logger)
    {
        _friendService = friendService;
        _userService = userService;
        _messageService = messageService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        try
        {
            var userId = GetUserIdFromClaims();
            if (userId == Guid.Empty)
            {
                _logger.LogWarning("User connected without valid claims");
                Context.Abort();
                return;
            }

            // Set user online status
            await _userService.SetUserOnlineStatusAsync(userId, true);

            // Add user to their own group for personal messages
            await Groups.AddToGroupAsync(Context.ConnectionId, userId.ToString());

            // Get user's friends and add to their groups
            var friendsResult = await _friendService.GetFriendsListAsync(userId);
            if (friendsResult.Success && friendsResult.Data != null)
            {
                foreach (var friend in friendsResult.Data)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, friend.Id.ToString());
                }
            }

            // Notify friends that user is online
            await NotifyFriendsOfStatusChange(userId, true);

            _logger.LogInformation("User {UserId} connected to chat hub", userId);
            await base.OnConnectedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OnConnectedAsync");
            throw;
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var userId = GetUserIdFromClaims();
            if (userId != Guid.Empty)
            {
                // Set user offline status
                await _userService.SetUserOnlineStatusAsync(userId, false);

                // Notify friends that user is offline
                await NotifyFriendsOfStatusChange(userId, false);

                _logger.LogInformation("User {UserId} disconnected from chat hub", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OnDisconnectedAsync");
        }
    }

    public async Task SendMessage(string receiverId, string message)
    {
        try
        {
            var senderId = GetUserIdFromClaims();
            if (senderId == Guid.Empty)
            {
                await Clients.Caller.SendAsync("Error", "Authentication required");
                return;
            }

            if (!Guid.TryParse(receiverId, out var receiverGuid))
            {
                await Clients.Caller.SendAsync("Error", "Invalid receiver ID");
                return;
            }

            // Check if users are friends
            var areFriendsResult = await _friendService.AreFriendsAsync(senderId, receiverGuid);
            if (!areFriendsResult.Success || !areFriendsResult.Data)
            {
                await Clients.Caller.SendAsync("Error", "You can only send messages to friends");
                return;
            }

            // Save message to database using MessageService
            var messageResult = await _messageService.SendMessageAsync(senderId, receiverGuid, message);
            if (!messageResult.Success)
            {
                await Clients.Caller.SendAsync("Error", messageResult.Message);
                return;
            }

            // Send message to receiver's group
            await Clients.Group(receiverGuid.ToString()).SendAsync("ReceiveMessage", 
                messageResult.Data.SenderId.ToString(), 
                messageResult.Data.Message);

            // Send confirmation to sender
            await Clients.Caller.SendAsync("MessageSent", messageResult.Data);

            _logger.LogInformation("Message sent from {SenderId} to {ReceiverId}", senderId, receiverGuid);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message from {SenderId} to {ReceiverId}",
                GetUserIdFromClaims(), receiverId);
            await Clients.Caller.SendAsync("Error", "Failed to send message");
        }
    }

    public async Task Typing(string receiverId, bool isTyping)
    {
        try
        {
            var senderId = GetUserIdFromClaims();
            if (senderId == Guid.Empty)
                return;

            if (!Guid.TryParse(receiverId, out var receiverGuid))
                return;

            // Check if users are friends
            var areFriendsResult = await _friendService.AreFriendsAsync(senderId, receiverGuid);
            if (!areFriendsResult.Success || !areFriendsResult.Data)
                return;

            // Send typing notification to receiver
            await Clients.Group(receiverGuid.ToString()).SendAsync("UserTyping", senderId, isTyping);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending typing notification");
        }
    }

    public async Task MarkMessageAsRead(string messageId)
    {
        try
        {
            var userId = GetUserIdFromClaims();
            if (userId == Guid.Empty)
            {
                await Clients.Caller.SendAsync("Error", "Authentication required");
                return;
            }

            if (!Guid.TryParse(messageId, out var messageGuid))
            {
                await Clients.Caller.SendAsync("Error", "Invalid message ID");
                return;
            }

            // Mark message as read using MessageService
            var result = await _messageService.MarkMessageAsReadAsync(messageGuid, userId);
            if (!result.Success)
            {
                await Clients.Caller.SendAsync("Error", result.Message);
                return;
            }

            _logger.LogInformation("Message {MessageId} marked as read by {UserId}", messageGuid, userId);

            await Clients.Caller.SendAsync("MessageRead", messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking message as read");
            await Clients.Caller.SendAsync("Error", "Failed to mark message as read");
        }
    }

    public async Task GetOnlineFriends()
    {
        try
        {
            var userId = GetUserIdFromClaims();
            if (userId == Guid.Empty)
            {
                await Clients.Caller.SendAsync("Error", "Authentication required");
                return;
            }

            var friendsResult = await _friendService.GetFriendsListAsync(userId);
            if (friendsResult.Success && friendsResult.Data != null)
            {
                var onlineFriends = friendsResult.Data.Where(f => f.IsOnline).ToList();
                await Clients.Caller.SendAsync("OnlineFriends", onlineFriends);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting online friends for user {UserId}", GetUserIdFromClaims());
            await Clients.Caller.SendAsync("Error", "Failed to get online friends");
        }
    }

    private Guid GetUserIdFromClaims()
    {
        var userIdClaim = Context.User?.FindFirst("UserId")?.Value;
        if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return Guid.Empty;
    }

    private async Task NotifyFriendsOfStatusChange(Guid userId, bool isOnline)
    {
        try
        {
            var friendsResult = await _friendService.GetFriendsListAsync(userId);
            if (friendsResult.Success && friendsResult.Data != null)
            {
                foreach (var friend in friendsResult.Data)
                {
                    await Clients.Group(friend.Id.ToString()).SendAsync("FriendStatusChanged", userId, isOnline);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying friends of status change for user {UserId}", userId);
        }
    }
}