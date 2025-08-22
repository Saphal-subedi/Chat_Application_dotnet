using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public class FriendDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("isOnline")]
    public bool IsOnline { get; set; }

    [JsonPropertyName("lastSeen")]
    public DateTime? LastSeen { get; set; }
} 