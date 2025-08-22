using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.Models;

public class Message
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public Guid SenderId { get; set; }
    
    [Required]
    public Guid ReceiverId { get; set; }
    
    [Required]
    [MaxLength(1000)]
    public string Body { get; set; } = string.Empty; // Will be encrypted in Phase 4
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    public bool IsRead { get; set; } = false;
    
    public bool IsDeleted { get; set; } = false;
    
    public DateTime? DeletedAt { get; set; }
    
    // Navigation properties
    public virtual User Sender { get; set; } = null!;
    public virtual User Receiver { get; set; } = null!;
} 