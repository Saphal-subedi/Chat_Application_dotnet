namespace BananaChatClient.MVC.Models
{
    public class UserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Avatar { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public DateTime? LastSeen { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class MessageViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
        public string SenderUsername { get; set; } = string.Empty;
        public string SenderAvatar { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsOwnMessage { get; set; }
    }

    public class ChatViewModel
    {
        public string FriendId { get; set; } = string.Empty;
        public string FriendUsername { get; set; } = string.Empty;
        public string FriendAvatar { get; set; } = string.Empty;
        public bool FriendIsOnline { get; set; }
        public List<MessageViewModel> Messages { get; set; } = new();
    }
} 