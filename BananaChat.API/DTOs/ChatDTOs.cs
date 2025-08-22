using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.DTOs;

public record ChatMessageDto
{
    public Guid Id { get; init; }
    public Guid SenderId { get; init; }
    public Guid ReceiverId { get; init; }
    public string Message { get; init; } = string.Empty;
    public DateTime SentAt { get; init; }
    public bool IsRead { get; init; }
}

public record SendMessageRequest
{
    [Required]
    public Guid ReceiverId { get; init; }

    [Required]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Message must be between 1 and 1000 characters")]
    public string Message { get; init; } = string.Empty;
}

public record MessageHistoryRequest
{
    [Required]
    public Guid FriendId { get; init; }

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public record MessageHistoryResponse
{
    public List<ChatMessageDto> Messages { get; init; } = new();
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public bool HasMore { get; init; }
}

public record OnlineStatusDto
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public bool IsOnline { get; init; }
    public DateTime? LastSeen { get; init; }
}

public record TypingNotificationDto
{
    public Guid SenderId { get; init; }
    public Guid ReceiverId { get; init; }
    public bool IsTyping { get; init; }
    public DateTime Timestamp { get; init; }
} 