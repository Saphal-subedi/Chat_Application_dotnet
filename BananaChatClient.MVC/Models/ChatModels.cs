using System.ComponentModel.DataAnnotations;

namespace BananaChatClient.MVC.Models;

public class ChatMessageViewModel
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsRead { get; set; }
    public string SenderUsername { get; set; } = string.Empty;
    public string ReceiverUsername { get; set; } = string.Empty;
    public bool IsFromCurrentUser { get; set; }
}

public class SendMessageViewModel
{
    [Required(ErrorMessage = "Receiver ID is required")]
    public Guid ReceiverId { get; set; }
    
    [Required(ErrorMessage = "Message is required")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Message must be between 1 and 1000 characters")]
    public string Message { get; set; } = string.Empty;
}

public class MessageHistoryViewModel
{
    public List<ChatMessageViewModel> Messages { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
    public Guid FriendId { get; set; }
    public string FriendUsername { get; set; } = string.Empty;
}

public class OnlineStatusViewModel
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public bool IsOnline { get; set; }
    public DateTime? LastSeen { get; set; }
}

public class TypingNotificationViewModel
{
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public bool IsTyping { get; set; }
    public DateTime Timestamp { get; set; }
} 