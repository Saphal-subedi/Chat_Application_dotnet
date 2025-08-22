using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public class FriendRequestDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("senderUsername")]
    public string SenderUsername { get; set; } = string.Empty;

    [JsonPropertyName("senderEmail")]
    public string SenderEmail { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("sentAt")]
    public DateTime SentAt { get; set; }
} 