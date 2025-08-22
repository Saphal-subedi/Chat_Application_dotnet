using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.DTOs;

// DTOs for User Management
public record UserProfileDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public bool IsVerified { get; init; }
    public bool IsOnline { get; init; }
    public DateTime? LastSeen { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? DeletedAt { get; init; }
}

public record UpdateUserProfileDto
{
    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores")]
    public string Username { get; init; } = string.Empty;
}

public record UserListDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public bool IsOnline { get; init; }
    public DateTime? LastSeen { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record UserSearchDto
{
    [StringLength(50, ErrorMessage = "Search term cannot exceed 50 characters")]
    public string SearchTerm { get; init; } = string.Empty;
    
    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize { get; init; } = 20;
    
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1")]
    public int PageNumber { get; init; } = 1;
}

public record UserOperationDto
{
    [Required]
    public Guid UserId { get; init; }
    
    [Required]
    [RegularExpression("^(Delete|Deactivate|Reactivate)$", ErrorMessage = "Operation must be either 'Delete', 'Deactivate', or 'Reactivate'")]
    public string Operation { get; init; } = string.Empty;
}

public record UserSummaryDto
{
    public int TotalUsers { get; init; }
    public int OnlineUsers { get; init; }
    public int VerifiedUsers { get; init; }
    public int DeletedUsers { get; init; }
} 