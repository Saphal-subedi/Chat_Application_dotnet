using System.ComponentModel.DataAnnotations;

namespace BananaChatClient.MVC.Models;

public class FriendViewModel
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsOnline { get; set; }
    public DateTime LastSeen { get; set; }
    public int UnreadMessageCount { get; set; }
}

public class FriendRequestViewModel
{
    public Guid Id { get; set; }
    public string SenderUsername { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
}

public class SendFriendRequestViewModel
{
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string ReceiverEmail { get; set; } = string.Empty;
}

public class UpdateFriendRequestViewModel
{
    [Required(ErrorMessage = "Request ID is required")]
    public Guid RequestId { get; set; }
    
    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(Accepted|Rejected)$", ErrorMessage = "Status must be either 'Accepted' or 'Rejected'")]
    public string Status { get; set; } = string.Empty;
}

public class FriendRequestSummaryViewModel
{
    public int PendingRequests { get; set; }
    public int TotalFriends { get; set; }
    public int OnlineFriends { get; set; }
} 