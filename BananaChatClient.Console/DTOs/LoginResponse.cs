using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public class LoginResponse
{
    [JsonPropertyName("userId")]
    public Guid UserId { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("emailAddress")]
    public string? EmailAddress { get; set; }

    [JsonPropertyName("requiresOtp")]
    public bool RequiresOtp { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
} 