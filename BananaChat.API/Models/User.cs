using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.Models;

public class User
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string EmailAddress { get; set; } = string.Empty;
    
    [Required]
    [StringLength(64)] // SHA-256 hash is 64 characters
    public string PasswordHash { get; set; } = string.Empty;
    
    public bool IsVerified { get; set; } = false;
    
    public bool IsOnline { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set; }
    public DateTime? LastSeen { get; set; }
    
    // Soft delete fields
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    
    // Navigation properties for relationships
    public virtual ICollection<FriendRequest> SentFriendRequests { get; set; } = new List<FriendRequest>();
    public virtual ICollection<FriendRequest> ReceivedFriendRequests { get; set; } = new List<FriendRequest>();
    public virtual ICollection<Friend> Friends { get; set; } = new List<Friend>();
    public virtual ICollection<Friend> FriendsOf { get; set; } = new List<Friend>();
    public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
} 