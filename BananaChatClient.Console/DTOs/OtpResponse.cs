using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public class OtpResponse
{
    [JsonPropertyName("otp")]
    public string? Otp { get; set; }

    [JsonPropertyName("expiresAt")]
    public DateTime ExpiresAt { get; set; }
} 