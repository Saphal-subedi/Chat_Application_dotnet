using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.DTOs;

// DTOs for Friend Management
public record SendFriendRequestDto
{
    [Required]
    [EmailAddress]
    public string ReceiverEmail { get; init; } = string.Empty;
}

public record FriendRequestResponseDto
{
    public Guid Id { get; init; }
    public string SenderUsername { get; init; } = string.Empty;
    public string SenderEmail { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime SentAt { get; init; }
}

public record FriendListDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsOnline { get; init; }
    public DateTime LastSeen { get; init; }
}

public record UpdateFriendRequestDto
{
    [Required]
    public Guid RequestId { get; init; }
    
    [Required]
    [RegularExpression("^(Accepted|Rejected)$", ErrorMessage = "Status must be either 'Accepted' or 'Rejected'")]
    public string Status { get; init; } = string.Empty;
}

public record FriendRequestSummaryDto
{
    public int PendingRequests { get; init; }
    public int TotalFriends { get; init; }
    public int OnlineFriends { get; init; }
} 