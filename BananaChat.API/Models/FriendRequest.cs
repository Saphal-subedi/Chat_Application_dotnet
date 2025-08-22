using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.Models;

public class FriendRequest
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public Guid SenderId { get; set; }
    
    [Required]
    public Guid ReceiverId { get; set; }
    
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected, Removed
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual User Sender { get; set; } = null!;
    public virtual User Receiver { get; set; } = null!;
} 