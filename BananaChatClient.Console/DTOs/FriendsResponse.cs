using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public class FriendsResponse
{
    [JsonPropertyName("friends")]
    public List<FriendDto> Friends { get; set; } = new();

    [JsonPropertyName("pendingRequests")]
    public List<FriendDto> PendingRequests { get; set; } = new();
} 